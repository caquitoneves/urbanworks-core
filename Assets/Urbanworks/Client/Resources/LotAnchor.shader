Shader "Urbanworks/Lot Anchor"
{
    Properties
    {
        [HDR] _Halo ("Halo", Color) = (1,0.54,0.24,1)
        _Strength ("Halo intensity", Float) = 0.72
        _Ring ("State ring", Float) = 0
        _Shape ("Halo, edge beam, or tether", Float) = 0
    }
    SubShader
    {
        Tags { "Queue" = "Transparent+10" "RenderType" = "Transparent" }
        Pass
        {
            Cull Off
            ZWrite Off
            ZTest LEqual
            Blend One One
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"
            struct Varyings { float4 pos : SV_POSITION; float2 uv : TEXCOORD0; };
            float4 _Halo;
            float _Strength, _Ring, _Shape;
            Varyings vert(appdata_base v)
            {
                Varyings o;
                o.pos = UnityObjectToClipPos(v.vertex);
                o.uv = v.texcoord.xy;
                return o;
            }
            float4 frag(Varyings i) : SV_Target
            {
                float2 p = i.uv * 2 - 1;
                if (_Shape > 1.5)
                {
                    float vertical = smoothstep(0,.18,i.uv.y) * (1-smoothstep(.83,1,i.uv.y));
                    return float4(_Halo.rgb * exp(-p.x*p.x*16) * vertical * .26,0);
                }
                if (_Shape > .5)
                {
                    float tip = saturate(1-p.y*p.y);
                    float fade = smoothstep(0,.6,tip);
                    float across = p.x/max(.08,tip);
                    float pale = exp(-across*across*26);
                    float aura = exp(-across*across*7);
                    return float4((float3(1,.93,.82)*pale*(1.6+_Strength*1.15) +
                        float3(.29,.54,1)*aura*.46)*fade,0);
                }
                float r = length(p);
                // Lightweight bloom falloff local to the marker; no camera-wide post effect.
                float edge = r-.56;
                float halo = (exp(-edge*edge*660)*.86 + exp(-edge*edge*68)*.34) * _Strength;
                halo *= smoothstep(.12,.38,r) * (1-smoothstep(.77,1,r));
                float ring = (1-smoothstep(.017,.057,abs(r-.76)))*_Ring*.69;
                return float4(_Halo.rgb*halo + float3(.13,.83,.93)*ring,0);
            }
            ENDCG
        }
    }
}
