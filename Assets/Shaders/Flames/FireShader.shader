Shader "Custom/PixelatedFlame"
{
    Properties
    {
        [Header(Pixels)]
        _PixelCount ("Pixel Count", Float) = 128

        [Header(Flame Shape)]
        _Speed ("Speed", Float) = 1.0
        _Flame_Height ("Flame Height", Range(0, 5)) = 1.0
        _Scroll_Direction_A ("Scroll Direction A", Vector) = (0, -1, 0, 0)
        _Scroll_Direction_B ("Scroll Direction B", Float) = 0.0

        [Header(Color)]
        _Background_Color ("Background Color", Color) = (0.698, 0, 0, 1)
        _Base_Color ("Base Color", Color) = (0.755, 0.467, 0, 1)
        _Highlight_Color ("Highlight Color", Color) = (0.933, 0.867, 0.510, 1)
        _Brightness ("Brightness", Float) = 2.0

        [Header(Alpha)]
        _Alpha ("Alpha", Range(0, 1)) = 1.0
        _Alpha_Clip_Threshold ("Alpha Clip Threshold", Range(0, 1)) = 0.2
    }

    SubShader
    {
        Tags 
        { 
            "RenderPipeline" = "UniversalPipeline" 
            "RenderType" = "TransparentCutout" 
            "Queue" = "AlphaTest" 
        }
        Cull Off

        Pass
        {
            Name "Unlit"
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            struct Attributes
            {
                float4 positionOS : POSITION;
                float2 uv : TEXCOORD0;
            };

            struct Varyings
            {
                float4 positionHCS : SV_POSITION;
                float2 uv : TEXCOORD0;
                float3 posOS : TEXCOORD1;
            };

            CBUFFER_START(UnityPerMaterial)
                float _PixelCount;
                float _Speed;
                float _Flame_Height;
                float4 _Scroll_Direction_A;
                float _Scroll_Direction_B;
                float4 _Background_Color;
                float4 _Base_Color;
                float4 _Highlight_Color;
                float _Brightness;
                float _Alpha;
                float _Alpha_Clip_Threshold;
            CBUFFER_END

            // --- Helper Math Functions matching Shader Graph nodes ---
            float2 Twirl(float2 uv, float2 center, float strength, float2 offset)
            {
                float2 delta = uv - center;
                float angle = strength * length(delta);
                float s = sin(angle);
                float c = cos(angle);
                float2 rotated = float2(c * delta.x - s * delta.y, s * delta.x + c * delta.y);
                return rotated + center + offset;
            }

            float2 Hash22(float2 p)
            {
                float3 p3 = frac(float3(p.xyx) * float3(0.1031, 0.1030, 0.0973));
                p3 += dot(p3, p3.yzx + 33.33);
                return frac((p3.xx + p3.yz) * p3.zy);
            }

            float Voronoi(float2 uv, float angleOffset, float cellDensity)
            {
                float2 g = floor(uv * cellDensity);
                float2 f = frac(uv * cellDensity);
                float minDist = 8.0;

                for (int y = -1; y <= 1; y++)
                {
                    for (int x = -1; x <= 1; x++)
                    {
                        float2 lattice = float2(x, y);
                        float2 rand = Hash22(g + lattice);
                        float2 offset = 0.5 + 0.5 * sin(angleOffset + 6.2831 * rand);
                        float d = length(lattice + offset - f);
                        minDist = min(minDist, d);
                    }
                }
                return minDist;
            }

            float GradientNoise(float2 uv, float scale)
            {
                float2 p = uv * scale;
                float2 i = floor(p);
                float2 f = frac(p);
                float2 u = f * f * (3.0 - 2.0 * f);

                float2 a = Hash22(i) * 2.0 - 1.0;
                float2 b = Hash22(i + float2(1.0, 0.0)) * 2.0 - 1.0;
                float2 c = Hash22(i + float2(0.0, 1.0)) * 2.0 - 1.0;
                float2 d = Hash22(i + float2(1.0, 1.0)) * 2.0 - 1.0;

                float v00 = dot(a, f);
                float v10 = dot(b, f - float2(1.0, 0.0));
                float v01 = dot(c, f - float2(0.0, 1.0));
                float v11 = dot(d, f - float2(1.0, 1.0));

                return lerp(lerp(v00, v10, u.x), lerp(v01, v11, u.x), u.y) + 0.5;
            }

            Varyings vert(Attributes IN)
            {
                Varyings OUT;
                OUT.positionHCS = TransformObjectToHClip(IN.positionOS.xyz);
                OUT.uv = IN.uv;
                OUT.posOS = IN.positionOS.xyz; // Pass baked object position
                return OUT;
            }

            half4 frag(Varyings IN) : SV_Target
            {

                // 1. Pixelate UVs (Works with SpriteRenderer batching & rotation!)
                float width = length(fwidth(IN.posOS.x));
                float height = length(fwidth(IN.posOS.y));
                float2 uvStep = fwidth(IN.uv);
    
                // Calculate true world-space width-to-height ratio per UV unit
                float aspect = (width / max(uvStep.x, 0.00001)) / max(height / max(uvStep.y, 0.00001), 0.00001);

                float2 grid = max(float2(_PixelCount, _PixelCount / aspect), 1.0);
                float2 pixUV = (round((IN.uv * grid) - 0.5) + 0.5) / grid;

                float scaledTime = _Time.y * _Speed;

                // 2. Twirl + Voronoi Branch
                float2 twirledUV = Twirl(pixUV, float2(0.5, 0.5), 1.0, float2(0.0, 0.0));
                float2 voronoiUV = twirledUV + float2(0.0, scaledTime * _Scroll_Direction_B);
                float voronoi = Voronoi(voronoiUV, 2.0, 5.0);

                // 3. Gradient Noise Branch
                float2 noiseUV = pixUV + (scaledTime * _Scroll_Direction_A.xy);
                float gNoise = GradientNoise(noiseUV, 10.0);

                // 4. Vertical Flame Height Mask
                float heightMask = pow(saturate(1.0 - pixUV.y), 2.0) * _Flame_Height;

                // 5. Combine Masks & Remap
                float baseNoise = lerp(2.0, 5.0, GradientNoise(float2(-1.0, -1.0), 10.0));
                float flameShape = (voronoi * baseNoise) * (gNoise * heightMask);

                // 6. Color Layers
                float3 highlight = smoothstep(0.25, 1.0, flameShape) * _Highlight_Color.rgb;
                float3 baseCol = smoothstep(0.0, 1.0, flameShape) * _Base_Color.rgb;
                float3 bgCol = flameShape * _Background_Color.rgb;

                float3 finalColor = max((highlight + baseCol + bgCol) * _Brightness, 0.0);

                // 7. Alpha & Clipping
                float alpha = flameShape * _Alpha;
                clip(alpha - _Alpha_Clip_Threshold);

                return half4(finalColor, alpha);
            }
            ENDHLSL
        }
    }
}
