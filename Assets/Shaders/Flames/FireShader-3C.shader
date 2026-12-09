Shader "Custom/ThreeColorPixelFire"
{
    Properties
    {
        [Header(Flame Shape)]
        _Speed ("Speed", Float) = 1.0
        _Flame_Height ("Flame Height", Float) = 1.0
        _Scroll_Direction_A ("Scroll Direction A", Vector) = (0, -1, 0, 0)
        _Scroll_Direction_B ("Scroll Direction B", Float) = 0.0

        [Header(Color)]
        _Background_Color ("Background Color", Color) = (0.698, 0.0, 0.0, 1.0)
        _Base_Color ("Base Color", Color) = (0.755, 0.467, 0.0, 1.0)
        _Highlight_Color ("Highlight Color", Color) = (0.933, 0.867, 0.510, 1.0)
        _Brightness ("Brightness", Float) = 2.0

        [Header(Color Thresholds)]
        _Base_Threshold ("Base Color Threshold", Range(0, 1)) = 0.25
        _Highlight_Threshold ("Highlight Color Threshold", Range(0, 1)) = 0.55

        [Header(Alpha)]
        _Alpha ("Alpha", Float) = 1.0
        _Alpha_Clip_Threshold ("Alpha Clip Threshold", Range(0, 1)) = 0.2

        [Header(Pixels)]
        _PixelCount ("PixelCount", Float) = 128.0
    }

    SubShader
    {
        Tags 
        { 
            "RenderPipeline" = "UniversalPipeline"
            "RenderType" = "Transparent"
            "Queue" = "Transparent"
        }

        Pass
        {
            Name "Universal Forward"
            Tags { "LightMode" = "UniversalForward" }

            Blend SrcAlpha OneMinusSrcAlpha
            ZWrite Off
            Cull Off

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
            };

            CBUFFER_START(UnityPerMaterial)
                float _Speed;
                float _Flame_Height;
                float4 _Scroll_Direction_A;
                float _Scroll_Direction_B;
                float4 _Background_Color;
                float4 _Base_Color;
                float4 _Highlight_Color;
                float _Brightness;
                float _Base_Threshold;
                float _Highlight_Threshold;
                float _Alpha;
                float _Alpha_Clip_Threshold;
                float _PixelCount;
            CBUFFER_END

            // --- Unity Shader Graph Noise & UV Functions ---

            float2 Unity_Twirl(float2 UV, float2 Center, float Strength, float2 Offset)
            {
                float2 delta = UV - Center;
                float angle = Strength * length(delta);
                float x = cos(angle) * delta.x - sin(angle) * delta.y;
                float y = sin(angle) * delta.x + cos(angle) * delta.y;
                return float2(x + Center.x + Offset.x, y + Center.y + Offset.y);
            }

            float2 Unity_GradientNoise_Dir(float2 p)
            {
                p = p % 289;
                float x = (34 * p.x + 1) * p.x % 289 + p.y;
                x = (34 * x + 1) * x % 289;
                x = frac(x / 41) * 2 - 1;
                return normalize(float2(x - floor(x + 0.5), abs(x) - 0.5));
            }

            float Unity_GradientNoise(float2 UV, float Scale)
            {
                float2 p = UV * Scale;
                float2 ip = floor(p);
                float2 fp = frac(p);
                float d00 = dot(Unity_GradientNoise_Dir(ip), fp);
                float d01 = dot(Unity_GradientNoise_Dir(ip + float2(0, 1)), fp - float2(0, 1));
                float d10 = dot(Unity_GradientNoise_Dir(ip + float2(1, 0)), fp - float2(1, 0));
                float d11 = dot(Unity_GradientNoise_Dir(ip + float2(1, 1)), fp - float2(1, 1));
                fp = fp * fp * fp * (fp * (fp * 6 - 15) + 10);
                return lerp(lerp(d00, d01, fp.y), lerp(d10, d11, fp.y), fp.x) + 0.5;
            }

            float2 Unity_Voronoi_RandomVector(float2 UV, float offset)
            {
                float2x2 m = float2x2(15.27, 47.63, 99.41, 89.98);
                UV = frac(sin(mul(UV, m)) * 46839.32);
                return float2(sin(UV.y * offset) * 0.5 + 0.5, cos(UV.x * offset) * 0.5 + 0.5);
            }

            float Unity_Voronoi(float2 UV, float AngleOffset, float CellDensity)
            {
                float2 g = floor(UV * CellDensity);
                float2 f = frac(UV * CellDensity);
                float res = 8.0;

                for (int y = -1; y <= 1; y++)
                {
                    for (int x = -1; x <= 1; x++)
                    {
                        float2 lattice = float2(x, y);
                        float2 offset = Unity_Voronoi_RandomVector(lattice + g, AngleOffset);
                        float d = distance(lattice + offset, f);
                        if (d < res)
                        {
                            res = d;
                        }
                    }
                }
                return res;
            }

            Varyings vert(Attributes IN)
            {
                Varyings OUT;
                OUT.positionHCS = TransformObjectToHClip(IN.positionOS.xyz);
                OUT.uv = IN.uv;
                return OUT;
            }

            half4 frag(Varyings IN) : SV_Target
            {
                // 1. Pixelation step from your graph
                float2 pixelUV = round(IN.uv * _PixelCount) / _PixelCount;

                // 2. Time & Scroll setup
                float t = _Time.y * _Speed;
                float2 scrollA = t * _Scroll_Direction_A.xy;
                float2 scrollB = float2(t * _Scroll_Direction_B, t * _Scroll_Direction_B);

                // 3. Flame Mask (Vertical gradient + Gradient Noise)
                float verticalMask = pow(saturate(1.0 - pixelUV.y), 2.0) * _Flame_Height;
                float flameNoise = Unity_GradientNoise(pixelUV + scrollA, 10.0);
                float flameShape = flameNoise * verticalMask;

                // 4. Twirled Voronoi distortion
                float2 twirledUV = Unity_Twirl(pixelUV, float2(0.5, 0.5), 1.0, float2(0.0, 0.0));
                float warpNoise = Unity_GradientNoise(pixelUV, 10.0);
                float remapNoise = lerp(2.0, 5.0, warpNoise); // Remap [0,1] -> [2,5]
                float voronoi = Unity_Voronoi(twirledUV + scrollB, remapNoise, 5.0);

                // 5. Combine Flame Shape & Voronoi
                float combinedMask = voronoi * flameShape;

                // 6. Hard-edged 3-Color
                float baseMask = step(_Base_Threshold, combinedMask);
                float highlightMask = step(_Highlight_Threshold, combinedMask);

                float3 finalRGB = lerp(_Background_Color.rgb, _Base_Color.rgb, baseMask);
                finalRGB = lerp(finalRGB, _Highlight_Color.rgb, highlightMask);
                finalRGB *= _Brightness;

                // 7. Alpha & Alpha Clipping 
                // Alpha Threshold not working but whatevs
                float finalAlpha = saturate(max(finalRGB.r, max(finalRGB.g, finalRGB.b))) * _Alpha;
                clip(finalAlpha - (_Alpha_Clip_Threshold * _Alpha));

                return half4(finalRGB, finalAlpha);
            }
            ENDHLSL
        }
    }
}
