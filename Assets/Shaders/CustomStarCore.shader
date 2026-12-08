Shader "Custom/StarCore_2DSprite"
{
    Properties
    {
        [PerRendererData] _MainTex ("Sprite Texture", 2D) = "white" {}
        _NoiseTex ("Energy Noise Texture", 2D) = "gray" {}
        [NoScaleOffset] _OverlayTexture ("Overlay Texture (Dark/Stars)", 2D) = "black" {}

        _Speed ("Speed", Float) = 0.1
        _NoiseSpeed ("NoiseSpeed", Float) = 0.05
        _RadialShear ("RadialShear", Float) = 4.0
        _Twirl ("Twirl", Float) = 2.0
        _Blend ("Blend", Range(0.0, 1.0)) = 0.5
        _Contrast ("Contrast", Float) = 1.1
        _Strength ("Glow Falloff", Float) = 2.0
        [HDR] _Color ("Color", Color) = (1.0, 0.5, 0.1, 1.0)
        
        // Pixelation Controls
        _PixelCount ("Overlay PixelCount", Float) = 12.0
        _FinalPixelCount ("Final Pixel Count", Float) = 64.0
        _PixelOffset ("Pixel Offset (XY)", Vector) = (0.0, 0.0, 0.0, 0.0)
    }

    SubShader
    {
        Tags 
        { 
            "RenderPipeline" = "UniversalPipeline" 
            "Queue" = "Transparent" 
            "RenderType" = "Transparent" 
            "CanUseSpriteAtlas" = "True"
        }

        Blend SrcAlpha OneMinusSrcAlpha
        Cull Off
        ZWrite Off

        Pass
        {
            Name "SpriteUnlit"

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            struct Attributes
            {
                float4 positionOS : POSITION;
                float4 color      : COLOR;
                float2 uv         : TEXCOORD0;
            };

            struct Varyings
            {
                float4 positionHCS : SV_POSITION;
                half4 color        : COLOR;
                float2 uv          : TEXCOORD0;
            };

            TEXTURE2D(_MainTex);
            SAMPLER(sampler_MainTex);

            TEXTURE2D(_NoiseTex);
            SAMPLER(sampler_NoiseTex_linear_repeat);

            TEXTURE2D(_OverlayTexture);
            SAMPLER(sampler_OverlayTexture_point_repeat);

            CBUFFER_START(UnityPerMaterial)
                float4 _MainTex_ST;
                float4 _NoiseTex_ST;
                float _Speed;
                float _NoiseSpeed;
                float _RadialShear;
                float _Twirl;
                float _Blend;
                float _Contrast;
                float _Strength;
                half4 _Color;
                float _PixelCount;
                float _FinalPixelCount;
                float4 _PixelOffset;
            CBUFFER_END

            Varyings vert(Attributes IN)
            {
                Varyings OUT;
                OUT.positionHCS = TransformObjectToHClip(IN.positionOS.xyz);
                OUT.uv = TRANSFORM_TEX(IN.uv, _MainTex);
                OUT.color = IN.color;
                return OUT;
            }

            half4 frag(Varyings IN) : SV_Target
            {
                // 1. Pixelate UVs with Offset
                float finalPixels = max(1.0, _FinalPixelCount);
                float2 shiftedUV = IN.uv + _PixelOffset.xy;
                float2 uv = (floor(shiftedUV * finalPixels) / finalPixels) - _PixelOffset.xy;

                // Sample Sprite Texture from SpriteRenderer for alpha mask
                half4 spriteTex = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, uv);

                // 2. Twirl + Radial Shear
                float2 delta = uv - 0.5;
                float r2 = dot(delta, delta);
                float r = sqrt(r2);

                float angle = r * _Twirl;
                float s, c;
                sincos(angle, s, c);

                float2 twirled;
                twirled.x = c * delta.x - s * delta.y;
                twirled.y = s * delta.x + c * delta.y;

                float2 shearDir = float2(delta.y, -delta.x);
                float2 finalSwirlUV = (twirled + 0.5) + shearDir * (r2 * _RadialShear) + (_Time.y * _Speed);

                // 3. Sample Dedicated Noise Texture
                float tex1 = SAMPLE_TEXTURE2D(_NoiseTex, sampler_NoiseTex_linear_repeat, finalSwirlUV * _NoiseTex_ST.xy).r;
                float2 noiseUV = (uv * 1.5 * _NoiseTex_ST.xy) + float2(0.37, 0.73) + (_Time.y * _NoiseSpeed);
                float tex2 = SAMPLE_TEXTURE2D(_NoiseTex, sampler_NoiseTex_linear_repeat, noiseUV).r;

                float blended = lerp(tex1, abs(tex2 - tex1), _Blend);
                float pattern = saturate(pow(max(0.0001, blended), _Contrast));

                // 4. 2D Radial Core Glow
                float radialGlow = pow(saturate(1.0 - (r * 2.0)), max(0.1, _Strength));
                float combinedIntensity = pattern + radialGlow;

                // 5. Multiply by HDR Color & SpriteRenderer Color
                half3 baseColor = combinedIntensity * _Color.rgb * IN.color.rgb;

                // 6. Pixelated Overlay
                float overlayPixels = max(1.0, _PixelCount);
                float2 overlayUV = (floor(shiftedUV * overlayPixels) / overlayPixels) - _PixelOffset.xy;
                half3 overlayTex = SAMPLE_TEXTURE2D(_OverlayTexture, sampler_OverlayTexture_point_repeat, overlayUV).rgb;
                
                overlayTex = clamp(overlayTex, 0.0, 0.95);
                half3 finalRGB = baseColor / (1.0 - overlayTex);

                // Alpha from SpriteRenderer's Sprite
                half finalAlpha = spriteTex.a * IN.color.a * _Color.a;

                return half4(finalRGB, finalAlpha);
            }
            ENDHLSL
        }
    }
}
