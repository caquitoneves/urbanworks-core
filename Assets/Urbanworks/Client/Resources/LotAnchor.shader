Shader "Urbanworks/Lot Anchor"
{
    Properties
    {
        _Halo ("Halo", Color) = (1,0.54,0.24,1)
        _Strength ("Halo intensity", Float) = 0.72
        _Core ("Core radius", Float) = 0.16
        _Ring ("State ring", Float) = 0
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
            fixed4 _Halo;
            float _Strength, _Core, _Ring;
            Varyings vert(appdata_base v)
            {
                Varyings o;
                o.pos = UnityObjectToClipPos(v.vertex);
                o.uv = v.texcoord.xy;
                return o;
            }
            fixed4 frag(Varyings i) : SV_Target
            {
                float r = length(i.uv * 2 - 1);
                float halo = pow(saturate(1 - r),2.5) * _Strength;
                float core = _Core > 0 ? 1 - smoothstep(_Core * .52,_Core,r) : 0;
                float ring = (1 - smoothstep(.035,.115,abs(r - .62))) * _Ring * .7;
                return fixed4(_Halo.rgb * halo + fixed3(1,.93,.81) * core +
                    fixed3(.13,.83,.93) * ring,0);
            }
            ENDCG
        }
    }
}
