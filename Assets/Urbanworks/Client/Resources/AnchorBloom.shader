Shader "Hidden/Urbanworks/Anchor Bloom"
{
    Properties { _MainTex ("Source", 2D) = "black" {} }
    SubShader
    {
        Cull Off ZWrite Off ZTest Always
        CGINCLUDE
        #include "UnityCG.cginc"
        sampler2D _MainTex, _Bloom;
        float4 _MainTex_TexelSize;

        float3 Bright(float2 uv)
        {
            float3 color = tex2D(_MainTex,uv).rgb;
            float value = max(color.r,max(color.g,color.b));
            // The landscape shader can add up to .0325 of grain to a white surface.
            return color * (max(value-1.04,0) / max(value,.001));
        }

        float4 Extract(v2f_img i) : SV_Target
        {
            float2 t = .5*abs(_MainTex_TexelSize.xy);
            float3 light = Bright(i.uv+t) + Bright(i.uv-t)
                + Bright(i.uv+float2(t.x,-t.y)) + Bright(i.uv+float2(-t.x,t.y));
            return float4(light*.25,1);
        }

        float4 Blur(float2 uv,float2 step)
        {
            return tex2D(_MainTex,uv)*.24
                + (tex2D(_MainTex,uv+step*1.45)+tex2D(_MainTex,uv-step*1.45))*.29
                + (tex2D(_MainTex,uv+step*3.4)+tex2D(_MainTex,uv-step*3.4))*.09;
        }

        float4 BlurX(v2f_img i) : SV_Target
        {
            return Blur(i.uv,float2(_MainTex_TexelSize.x,0));
        }

        float4 BlurY(v2f_img i) : SV_Target
        {
            return Blur(i.uv,float2(0,_MainTex_TexelSize.y));
        }

        float4 Composite(v2f_img i) : SV_Target
        {
            float4 scene = tex2D(_MainTex,i.uv);
            scene.rgb += tex2D(_Bloom,i.uv).rgb*.85;
            return scene;
        }
        ENDCG

        Pass
        {
            CGPROGRAM
            #pragma vertex vert_img
            #pragma fragment Extract
            ENDCG
        }
        Pass
        {
            CGPROGRAM
            #pragma vertex vert_img
            #pragma fragment BlurX
            ENDCG
        }
        Pass
        {
            CGPROGRAM
            #pragma vertex vert_img
            #pragma fragment BlurY
            ENDCG
        }
        Pass
        {
            CGPROGRAM
            #pragma vertex vert_img
            #pragma fragment Composite
            ENDCG
        }
    }
}
