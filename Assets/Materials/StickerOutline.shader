// Sprite with a sticker-like outline computed from the sprite's alpha.
// Body and outline share one alpha, so fading or tinting never shows the outline through the body.
Shader "Sprites/Sticker Outline"
{
    Properties
    {
        [PerRendererData] _MainTex ("Sprite Texture", 2D) = "white" {}
        _Color ("Tint", Color) = (1,1,1,1)
        _OutlineColor ("Outline Color", Color) = (1,1,1,1)
        _OutlineWidth ("Outline Width (texture pixels)", Range(0, 32)) = 11
        [HideInInspector] _RendererColor ("RendererColor", Color) = (1,1,1,1)
        [HideInInspector] _Flip ("Flip", Vector) = (1,1,1,1)
        [PerRendererData] _AlphaTex ("External Alpha", 2D) = "white" {}
        [PerRendererData] _EnableExternalAlpha ("Enable External Alpha", Float) = 0
    }

    SubShader
    {
        Tags
        {
            "Queue"="Transparent"
            "IgnoreProjector"="True"
            "RenderType"="Transparent"
            "PreviewType"="Plane"
            "CanUseSpriteAtlas"="False"
        }

        Cull Off
        Lighting Off
        ZWrite Off
        Blend One OneMinusSrcAlpha

        Pass
        {
        CGPROGRAM
            #pragma vertex SpriteVert
            #pragma fragment frag
            #pragma target 3.0
            #pragma multi_compile_instancing
            #pragma multi_compile_local _ PIXELSNAP_ON
            #pragma multi_compile _ ETC1_EXTERNAL_ALPHA
            #include "UnitySprites.cginc"

            fixed4 _OutlineColor;
            float _OutlineWidth;
            float4 _MainTex_TexelSize;

            fixed4 frag(v2f IN) : SV_Target
            {
                fixed4 tex = SampleSpriteTexture(IN.texcoord);

                // Dilate the alpha: 16 directions x 3 distances
                float outline = 0;
                [unroll]
                for (int i = 0; i < 16; i++)
                {
                    float angle = i * 0.3926991; // 2 * PI / 16
                    float2 offset = float2(cos(angle), sin(angle)) * _MainTex_TexelSize.xy * _OutlineWidth;
                    outline = max(outline, tex2D(_MainTex, IN.texcoord + offset).a);
                    outline = max(outline, tex2D(_MainTex, IN.texcoord + offset * 0.66).a);
                    outline = max(outline, tex2D(_MainTex, IN.texcoord + offset * 0.33).a);
                }

                fixed3 body = tex.rgb * IN.color.rgb;
                fixed3 rgb = lerp(_OutlineColor.rgb, body, tex.a);
                fixed alpha = max(tex.a, outline * _OutlineColor.a) * IN.color.a;
                return fixed4(rgb * alpha, alpha);
            }
        ENDCG
        }
    }
}
