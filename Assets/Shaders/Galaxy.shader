Shader "Custom/AnimatedGalaxy"
{
    Properties
    {
        [Header(Retro Pixelation)]
        _PixelDensity ("Pixelation Resolution (0 = Off)", Range(0, 512)) = 0

        [Header(Main Galaxy and Stars)]
        _MainTex ("Nebula Noise Texture", 2D) = "white" {}
        _StarTex ("Starfield Texture", 2D) = "black" {}
        [HDR] _CoreColor ("Core Color", Color) = (1.5, 0.8, 2.0, 1)
        [HDR] _EdgeColor ("Outer Color", Color) = (0.1, 0.3, 1.2, 1)
        _SwirlStrength ("Swirl Strength", Float) = 3.0
        _SpinSpeed ("Spin Speed", Float) = 0.5
        _TwinkleSpeed ("Twinkle Speed", Float) = 2.0
        _BorderFade ("Outer Border Fade", Range(0.0, 0.5)) = 0.25

        [Header(Independent Extra Swirl Layer)]
        _SwirlTex ("Extra Swirl Texture", 2D) = "black" {}
        [HDR] _Swirl2Color ("Swirl 2 Tint", Color) = (1.0, 0.6, 1.8, 1)
        _Swirl2Center ("Swirl 2 Center (XY)", Vector) = (0.5, 0.5, 0, 0)
        _Swirl2Radius ("Swirl 2 Radius", Float) = 0.35
        _Swirl2Strength ("Swirl 2 Twist", Float) = 4.0
        _Swirl2Speed ("Swirl 2 Spin Speed", Float) = 0.8
    }
    SubShader
    {
        Tags { "RenderType"="Opaque" "Queue"="Geometry" }
        LOD 100

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            struct appdata
            {
                float4 vertex : POSITION;
                float2 uv : TEXCOORD0;
            };

            struct v2f
            {
                float2 uv : TEXCOORD0;
                float4 vertex : SV_POSITION;
            };

            // Pixelation Property
            float _PixelDensity;

            // Original Galaxy Properties
            sampler2D _MainTex;
            float4 _MainTex_ST;
            sampler2D _StarTex;
            float4 _StarTex_ST;

            float4 _CoreColor;
            float4 _EdgeColor;
            float _SwirlStrength;
            float _SpinSpeed;
            float _TwinkleSpeed;
            float _BorderFade;

            // Independent Extra Swirl Properties
            sampler2D _SwirlTex;
            float4 _SwirlTex_ST;
            float4 _Swirl2Color;
            float4 _Swirl2Center;
            float _Swirl2Radius;
            float _Swirl2Strength;
            float _Swirl2Speed;

            // Rotates UVs around (0.5, 0.5)
            float2 RotateUV(float2 uv, float angle)
            {
                float s = sin(angle);
                float c = cos(angle);
                uv -= 0.5;
                uv = float2(uv.x * c - uv.y * s, uv.x * s + uv.y * c);
                return uv + 0.5;
            }

            // Rotates UVs around a custom XY center
            float2 RotateUVAt(float2 uv, float2 center, float angle)
            {
                float s = sin(angle);
                float c = cos(angle);
                uv -= center;
                uv = float2(uv.x * c - uv.y * s, uv.x * s + uv.y * c);
                return uv + center;
            }

            // Folds UVs smoothly (0 -> 1 -> 0) so non-seamless textures never cut at borders
            float2 SeamlessUV(float2 uv)
            {
                return 1.0 - abs(frac(uv * 0.5) * 2.0 - 1.0);
            }

            v2f vert (appdata v)
            {
                v2f o;
                o.vertex = UnityObjectToClipPos(v.vertex);
                o.uv = v.uv;
                return o;
            }

            fixed4 frag (v2f i) : SV_Target
            {
                // ==========================================
                // 0. RETRO PIXELATION SNAP
                // ==========================================
                float2 uv = i.uv;
                if (_PixelDensity >= 1.0)
                {
                    float res = floor(_PixelDensity);
                    // + 0.5 samples from the center of each pixel block to avoid edge bleeding
                    uv = (floor(uv * res) + 0.5) / res;
                }

                // ==========================================
                // 1. ORIGINAL GALAXY & STARS
                // ==========================================
                float2 centeredUV = uv - 0.5;
                float dist = length(centeredUV);
                
                float angle = (1.0 - saturate(dist * 2.0)) * _SwirlStrength + (_Time.y * _SpinSpeed);
                float2 swirledUV = RotateUV(uv, angle);

                float2 nebulaUV = swirledUV * _MainTex_ST.xy + _MainTex_ST.zw;

                float noise1 = tex2D(_MainTex, SeamlessUV(nebulaUV + float2(_Time.x * 0.1, 0))).r;
                float noise2 = tex2D(_MainTex, SeamlessUV(nebulaUV * 1.5 - float2(0, _Time.x * 0.15))).r;
                float nebula = noise1 * noise2 * 2.0;

                fixed4 galaxyCol = lerp(_CoreColor, _EdgeColor, saturate(dist * 2.2)) * nebula;

                float2 baseStarUV = uv * _StarTex_ST.xy + _StarTex_ST.zw;
                float2 starUV1 = SeamlessUV(RotateUV(baseStarUV, _Time.y * _SpinSpeed * 0.4));
                float2 starUV2 = SeamlessUV(RotateUV(baseStarUV * 1.5, -_Time.y * _SpinSpeed * 0.2));
                
                float stars1 = tex2D(_StarTex, starUV1).r;
                float stars2 = tex2D(_StarTex, starUV2).r;
                
                float twinkle = sin(_Time.y * _TwinkleSpeed + uv.x * 20.0) * 0.5 + 0.5;
                float finalStars = (stars1 + stars2 * twinkle) * 1.5;

                // ==========================================
                // 2. INDEPENDENT EXTRA SWIRL LAYER
                // ==========================================
                float2 s2Center = _Swirl2Center.xy;
                float s2Dist = length(uv - s2Center);
                float s2NormDist = saturate(s2Dist / max(_Swirl2Radius, 0.001));
                
                float s2Mask = 1.0 - smoothstep(0.0, 1.0, s2NormDist);
                float s2Angle = (1.0 - s2NormDist) * _Swirl2Strength + (_Time.y * _Swirl2Speed);
                
                float2 s2SwirledUV = RotateUVAt(uv, s2Center, s2Angle);
                float2 s2TexUV = s2SwirledUV * _SwirlTex_ST.xy + _SwirlTex_ST.zw;
                
                fixed4 swirl2Sample = tex2D(_SwirlTex, SeamlessUV(s2TexUV));
                fixed4 extraSwirlCol = swirl2Sample * _Swirl2Color * s2Mask;

                // ==========================================
                // 3. COMBINE & APPLY OUTER BORDER FADE
                // ==========================================
                float edgeMask = 1.0 - smoothstep(0.5 - _BorderFade, 0.5, dist);

                return (galaxyCol + finalStars + extraSwirlCol) * edgeMask;
            }
            ENDCG
        }
    }
}
