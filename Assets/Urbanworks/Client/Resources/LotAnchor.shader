Shader "Urbanworks/Lot Anchor"
{
    Properties
    {
        [HDR] _Halo ("Halo", Color) = (1,0.54,0.24,1)
        _Strength ("Halo intensity", Float) = 0.72
        _Beam ("Beam intensity", Float) = 0.78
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
            Offset -1, -1
            Blend One OneMinusSrcAlpha
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"
            struct Varyings { float4 pos : SV_POSITION; float2 uv : TEXCOORD0; };
            float4 _Halo;
            float _Strength, _Beam, _Shape;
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
                    float vertical = smoothstep(0,.25,i.uv.y) * (1-smoothstep(.67,1,i.uv.y));
                    return float4(_Halo.rgb * exp(-p.x*p.x*6) * vertical * .22,0);
                }
                if (_Shape > .5)
                {
                    float taper = saturate(1-p.y*p.y);
                    float fade = taper*taper;
                    float across = p.x/max(.36,taper);
                    float core = exp(-across*across*19);
                    float aura = exp(-across*across*5);
                    return float4((float3(1,.95,.85)*core*2.5*.56 +
                        float3(.12,.65,.85)*aura*.22)*fade*_Beam,0);
                }
                float r = length(p);
                float edge = r-.50;
                float halo = exp(-edge*edge*15) * (1-smoothstep(.64,1,r));
                float opacity = halo*_Strength;
                // A soft coverage term keeps the hue on pale curbs. Ribbons and tethers still add light.
                return float4(_Halo.rgb * (1.5*opacity),opacity*.54);
            }
            ENDCG
        }
    }
}
