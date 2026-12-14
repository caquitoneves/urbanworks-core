Shader "Urbanworks/Landscape"
{
    Properties { _Mode("Mode",Float)=0 }
    SubShader
    {
        Tags { "RenderType"="Opaque" }
        Blend SrcAlpha OneMinusSrcAlpha
        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 3.0
            #include "UnityCG.cginc"
            float _Mode;
            struct input_data { float4 pos:POSITION; float4 color:COLOR; float2 uv:TEXCOORD0; float2 paint:TEXCOORD1; };
            struct output_data { float4 pos:SV_POSITION; float3 color:COLOR; float2 world:TEXCOORD0; float2 uv:TEXCOORD1; float2 paint:TEXCOORD2; };
            output_data vert(input_data v)
            {
                output_data o;
                o.pos=UnityObjectToClipPos(v.pos);
                o.world=v.pos.xz; o.color=v.color.rgb; o.uv=v.uv; o.paint=v.paint;
                return o;
            }
            float hash2(float2 p)
            {
                float3 q=frac(p.xyx*.1031);
                q+=dot(q,q.yzx+33.33);
                return frac((q.x+q.y)*q.z);
            }
            float noise2(float2 p)
            {
                float2 a=floor(p), b=frac(p);
                b=b*b*(3-2*b);
                return lerp(lerp(hash2(a),hash2(a+float2(1,0)),b.x),
                            lerp(hash2(a+float2(0,1)),hash2(a+1),b.x),b.y);
            }
            float4 frag(output_data i):SV_Target
            {
                float2 p=i.world;
                float grain=(noise2(p*3)-.5)*.065;
                float3 rgb;
                float opacity=1;
                if(_Mode<.5)
                {
                    float v=.55*noise2(p*.013)+.27*noise2(p*.067)+.18*noise2(p*.36);
                    rgb=lerp(float3(.22,.34,.25),float3(.66,.68,.40),v)+grain;
                }
                else if(_Mode<1.5)
                {
                    if(i.paint.x>.5 && i.paint.x<1.5)clip(i.paint.y-frac(i.uv.y));
                    rgb=i.color+grain;
                    if(i.paint.x>2.5)
                    {
                        float joint=abs(frac(i.uv.y/2+.5)-.5);
                        rgb*=1-.20*(1-smoothstep(.005,.035,joint));
                    }
                }
                else if(i.paint.x<-.5)
                {
                    rgb=i.paint.x<-3.5?float3(.17,.55,.44):i.paint.x<-2.5?float3(.97,1,1):i.paint.x<-1.5?float3(.57,.93,1):float3(.025,.62,.96);
                    opacity=i.paint.x<-2.5?1:i.paint.x<-1.5?.81:.64;
                }
                else
                {
                    float x=abs(i.uv.x-.5)*i.paint.y;
                    float edge=max(0,i.paint.y*.5-x);
                    float pixel=max(.04,fwidth(x));
                    float glow=exp(-edge*1.6);
                    float rim=1-smoothstep(.08,.13+pixel,edge);
                    float dash=(1-smoothstep(.05,.10+pixel,x))*step(frac(i.uv.y/6),.51);
                    opacity=saturate(.38+.45*glow+.65*max(rim,dash));
                    rgb=lerp(float3(.055,.53,.84),float3(.24,.88,1),glow);
                    rgb=lerp(rgb,float3(.88,1,1),max(rim,dash));
                    if(_Mode>2.5)rgb=lerp(float3(.85,.09,.08),float3(1,.58,.45),max(rim,dash));
                }
                #ifndef UNITY_COLORSPACE_GAMMA
                    rgb=GammaToLinearSpace(saturate(rgb));
                #endif
                return float4(rgb,opacity);
            }
            ENDCG
        }
    }
}
