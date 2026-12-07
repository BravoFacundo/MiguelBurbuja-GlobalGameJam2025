// Animated air lines drawn inside the wind area (the quad has the exact size of the hitbox).
// Lines travel along local up (the wind direction), fade in at the fan, fade out at the end of the area
// and never go outside it, so the picture always matches where the wind pushes.
Shader "Sprites/Wind Flow"
{
    Properties
    {
        [PerRendererData] _MainTex ("Sprite Texture", 2D) = "white" {}
        _Color ("Color", Color) = (1,1,1,0.35)
        _Speed ("Speed (units per second)", Float) = 6
        _LaneSpacing ("Lane Spacing (units)", Float) = 0.45
        _StreakWidth ("Line Width (units)", Float) = 0.1
        _StreakLength ("Line Length (units)", Float) = 0.9
        _StreakGap ("Gap Between Lines (units)", Float) = 1.4
        _StartFade ("Fade In At The Fan (units)", Float) = 0.4
        _EndFade ("Fade Out At The End (part of the area)", Range(0, 0.5)) = 0.2
        _SideFade ("Side Fade (units)", Float) = 0.15
        _WaveAmplitude ("Wave Amplitude (units)", Float) = 0.12
        _WaveLength ("Wave Length (units)", Float) = 1.6
        _WaveSpeed ("Wave Speed (how fast each line wiggles)", Float) = 5
        _FillOpacity ("Area Fill Opacity", Range(0, 1)) = 0.06
        [HideInInspector] _RendererColor ("RendererColor", Color) = (1,1,1,1)
        [HideInInspector] _Flip ("Flip", Vector) = (1,1,1,1)
    }

    SubShader
    {
        Tags
        {
            "Queue"="Transparent"
            "IgnoreProjector"="True"
            "RenderType"="Transparent"
            "PreviewType"="Plane"
            "DisableBatching"="True"
        }

        Cull Off
        Lighting Off
        ZWrite Off
        Blend One OneMinusSrcAlpha

        Pass
        {
        CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            fixed4 _Color;
            fixed4 _RendererColor;
            float _Speed, _LaneSpacing, _StreakWidth, _StreakLength, _StreakGap;
            float _StartFade, _EndFade, _SideFade, _FillOpacity;
            float _WaveAmplitude, _WaveLength, _WaveSpeed;

            struct appdata
            {
                float4 vertex : POSITION;
                float2 uv : TEXCOORD0;
                fixed4 color : COLOR;
            };

            struct v2f
            {
                float4 pos : SV_POSITION;
                float2 uv : TEXCOORD0;
                float2 p : TEXCOORD1;    // Position inside the area in world units (x across, y along the wind)
                float2 size : TEXCOORD2; // Area size in world units
                float seed : TEXCOORD3;  // Different pattern per fan
                fixed4 color : COLOR;
            };

            float Hash(float n) { return frac(sin(n * 127.1) * 43758.5453); }

            v2f vert(appdata v)
            {
                v2f o;
                o.pos = UnityObjectToClipPos(v.vertex);
                o.uv = v.uv;
                // The quad is 1 x 1 unit, so its world size is its world scale
                o.size = float2(length(unity_ObjectToWorld._m00_m10_m20), length(unity_ObjectToWorld._m01_m11_m21));
                o.p = v.uv * o.size;
                float3 origin = unity_ObjectToWorld._m03_m13_m23;
                o.seed = Hash(origin.x * 0.37 + origin.y * 0.91);
                o.color = v.color * _Color * _RendererColor;
                return o;
            }

            fixed4 frag(v2f i) : SV_Target
            {
                // Lanes across the area, each line slightly off center and with its own speed
                float lane = floor(i.p.x / _LaneSpacing);
                float r1 = Hash(lane + i.seed * 17.0);
                float r2 = Hash(lane * 3.1 + i.seed * 5.0 + 1.7);
                float speed = _Speed * (0.85 + 0.3 * r2);
                float travelled = i.p.y - _Time.y * speed; // Moves with the line, so the wave travels with it

                // Sinuous lines: the lane center waves sideways, and the wave keeps changing over time so each line wiggles
                float wave = sin(travelled * 6.2831853 / _WaveLength + r1 * 6.2831853 + _Time.y * _WaveSpeed * (0.8 + 0.4 * r2)) * _WaveAmplitude;
                float laneCenter = (lane + 0.5 + (r1 - 0.5) * 0.5) * _LaneSpacing + wave;
                float across = 1.0 - smoothstep(_StreakWidth * 0.25, _StreakWidth * 0.5, abs(i.p.x - laneCenter));

                // Along the wind: lines moving away from the fan, with rounded ends
                float period = _StreakLength + _StreakGap;
                float s = frac(travelled / period + r1) * period;
                float along = smoothstep(0.0, _StreakLength * 0.3, s) * (1.0 - smoothstep(_StreakLength * 0.7, _StreakLength, s));

                // Fades: in at the fan, out at the end of the area, soft sides
                float zone = smoothstep(0.0, _StartFade, i.p.y)
                           * (1.0 - smoothstep(1.0 - _EndFade, 1.0, i.uv.y))
                           * smoothstep(0.0, _SideFade, i.p.x)
                           * smoothstep(0.0, _SideFade, i.size.x - i.p.x);

                float alpha = saturate(across * along + _FillOpacity) * zone * i.color.a;
                return fixed4(i.color.rgb * alpha, alpha);
            }
        ENDCG
        }
    }
}
