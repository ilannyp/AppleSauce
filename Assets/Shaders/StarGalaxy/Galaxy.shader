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
        [Toggle] _Swirl2KeepAspect ("Keep Swirl 2 1:1 Circular", Float) = 1
        _SwirlTex ("Extra Swirl Texture", 2D) = "black" {}
        [HDR] _Swirl2Color ("Swirl 2 Tint", Color) = (1.0, 0.6, 1.8, 1)
        _Swirl2Center ("Swirl 2 Center (XY)", Vector) = (0.5, 0.5, 0, 0)
        _Swirl2Radius ("Swirl 2 Radius", Float) = 0.35
        _Swirl2Strength ("Swirl 2 Twist", Float) = 4.0
        _Swirl2Speed ("Swirl 2 Spin Speed", Float) = 0.8
    }
    SubShader
    {
        // DisableBatching ensures unity_ObjectToWorld always keeps your exact Transform Scale
        Tags { "RenderType"="Opaque" "Queue"="Geometry" "DisableBatching"="True" }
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
                nointerpolation float2 gridRes : TEXCOORD1;
                nointerpolation float aspect : TEXCOORD2;
            };

            float _PixelDensity;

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

            float _Swirl2KeepAspect;
            sampler2D _SwirlTex;
            float4 _SwirlTex_ST;
            float4 _Swirl2Color;
            float4 _Swirl2Center;
            float _Swirl2Radius;
            float _Swirl2Strength;
            float _Swirl2Speed;

            float2 RotateUV(float2 uv, float angle)
            {
                float s = sin(angle);
                float c = cos(angle);
                uv -= 0.5;
                uv = float2(uv.x * c - uv.y * s, uv.x * s + uv.y * c);
                return uv + 0.5;
            }

            float2 RotateUVAt(float2 uv, float2 center, float angle)
            {
                float s = sin(angle);
                float c = cos(angle);
                uv -= center;
                uv = float2(uv.x * c - uv.y * s, uv.x * s + uv.y * c);
                return uv + center;
            }

            float2 SeamlessUV(float2 uv)
            {
                return 1.0 - abs(frac(uv * 0.5) * 2.0 - 1.0);
            }

            // Applies 1:1 aspect correction only when toggled on
            float2 ToAspectUV(float2 uv, float aspect, float keepAspect)
            {
                if (keepAspect > 0.5)
                {
                    uv.x = (uv.x - 0.5) * aspect + 0.5;
                }
                return uv;
            }

            v2f vert (appdata v)
            {
                v2f o;
                o.vertex = UnityObjectToClipPos(v.vertex);
                o.uv = v.uv;

                // Extract exact Transform X and Y scale once per vertex
                float scaleX = length(float3(unity_ObjectToWorld[0].x, unity_ObjectToWorld[1].x, unity_ObjectToWorld[2].x));
                float scaleY = length(float3(unity_ObjectToWorld[0].y, unity_ObjectToWorld[1].y, unity_ObjectToWorld[2].y));
                float aspect = scaleX / max(scaleY, 0.0001);

                o.aspect = aspect;

                float baseRes = floor(_PixelDensity);
                o.gridRes = max(float2(baseRes, round(baseRes / aspect)), 1.0);
                return o;
            }

            fixed4 frag (v2f i) : SV_Target
            {
                // 0. RETRO PIXELATION SNAP
                float2 uv = i.uv;
                if (_PixelDensity >= 1.0)
                {
                    uv = (floor(uv * i.gridRes) + 0.5) / i.gridRes;
                }

                // 1. ORIGINAL GALAXY & STARS (Follows the stretched rectangle aspect)
                float2 centeredUV = uv - 0.5;
                float dist = length(centeredUV);
                
                float angle = (1.0 - saturate(dist * 2.0)) * _SwirlStrength + (_Time.y * _SpinSpeed);
                float2 swirledUV = RotateUV(uv, angle);

                float2 nebulaUV = swirledUV * _MainTex_ST.xy + _MainTex_ST.zw;

                float noise1 = tex2Dlod(_MainTex, float4(SeamlessUV(nebulaUV + float2(_Time.x * 0.1, 0)), 0, 0)).r;
                float noise2 = tex2Dlod(_MainTex, float4(SeamlessUV(nebulaUV * 1.5 - float2(0, _Time.x * 0.15)), 0, 0)).r;
                float nebula = noise1 * noise2 * 2.0;

                fixed4 galaxyCol = lerp(_CoreColor, _EdgeColor, saturate(dist * 2.2)) * nebula;

                float2 baseStarUV = uv * _StarTex_ST.xy + _StarTex_ST.zw;
                float2 starUV1 = SeamlessUV(RotateUV(baseStarUV, _Time.y * _SpinSpeed * 0.4));
                float2 starUV2 = SeamlessUV(RotateUV(baseStarUV * 1.5, -_Time.y * _SpinSpeed * 0.2));
                
                float stars1 = tex2Dlod(_StarTex, float4(starUV1, 0, 0)).r;
                float stars2 = tex2Dlod(_StarTex, float4(starUV2, 0, 0)).r;
                
                float twinkle = sin(_Time.y * _TwinkleSpeed + uv.x * 20.0) * 0.5 + 0.5;
                float finalStars = (stars1 + stars2 * twinkle) * 1.5;

                // 2. INDEPENDENT EXTRA SWIRL LAYER (Uses its own aspect rule)
                float2 s2UV = ToAspectUV(uv, i.aspect, _Swirl2KeepAspect);
                float2 s2Center = ToAspectUV(_Swirl2Center.xy, i.aspect, _Swirl2KeepAspect);
                
                float s2Dist = length(s2UV - s2Center);
                float s2NormDist = saturate(s2Dist / max(_Swirl2Radius, 0.001));
                
                float s2Mask = 1.0 - smoothstep(0.0, 1.0, s2NormDist);
                float s2Angle = (1.0 - s2NormDist) * _Swirl2Strength + (_Time.y * _Swirl2Speed);
                
                float2 s2SwirledUV = RotateUVAt(s2UV, s2Center, s2Angle);
                float2 s2TexUV = s2SwirledUV * _SwirlTex_ST.xy + _SwirlTex_ST.zw;
                
                fixed4 swirl2Sample = tex2Dlod(_SwirlTex, float4(SeamlessUV(s2TexUV), 0, 0));
                fixed4 extraSwirlCol = swirl2Sample * _Swirl2Color * s2Mask;

                // 3. COMBINE & APPLY OUTER BORDER FADE
                float edgeMask = 1.0 - smoothstep(0.5 - _BorderFade, 0.5, dist);

                return (galaxyCol + finalStars + extraSwirlCol) * edgeMask;
            }
            ENDCG
        }
    }
}
