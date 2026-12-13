using System.Collections.Generic;
using UnityEngine;

namespace Urbanworks.Client
{
    public sealed partial class SketchView
    {
        private readonly Dictionary<Profile,Texture2D> thumbnails=new Dictionary<Profile,Texture2D>();
        private int hoveredProfile=-1;
        private float hoverSince;

        // Projeção inversa do tabuleiro. U atravessa a seção, V percorre o eixo.
        private Texture2D Thumbnail(Profile p)
        {
            if(thumbnails.TryGetValue(p,out var texture))return texture;
            const int W=320,H=198;
            var pixels=new Color32[W*H];
            float span=Mathf.Min(57,15+(float)p.width*1.65f);
            // Margem para a espessura lateral inclusive no perfil mais largo.
            float run=98-span;
            for(int y=0;y<H;y++)
            for(int x=0;x<W;x++)
            {
                float u=((x-W/2f)+1.8f*(y-H/2f))/6;
                float v=((x-W/2f)-1.8f*(y-H/2f))/6;
                if(Mathf.Abs(u)>span*.5f || Mathf.Abs(v)>run*.5f)
                {
                    if(Mathf.Abs(u+3)<span*.5f && Mathf.Abs(v-3)<run*.5f)
                        pixels[y*W+x]=new Color32(54,72,88,255);
                    continue;
                }
                double d=(u/span+.5)*p.width;
                for(int i=0;i<p.elements.Length;i++)
                {
                    var b=p.elements[i];
                    if(d>b.width){d-=b.width;continue;}
                    Color32 color=b.kind switch
                    {
                        "Sidewalk"=>new Color32(207,217,220,255),
                        "BikeLane"=>new Color32(38,197,170,255),
                        "BusLane"=>new Color32(205,89,78,255),
                        "Median" or "Verge"=>new Color32(124,179,93,255),
                        "Parking"=>new Color32(102,135,155,255),
                        "Barrier"=>new Color32(232,219,189,255),
                        "Shoulder"=>new Color32(121,128,139,255),
                        _=>new Color32(73,84,100,255)
                    };
                    float across=(float)(d/b.width);
                    float along=b.direction=="Backward"?-v:v;
                    if(b.kind=="Sidewalk" && Mathf.Repeat(v,6)<.38f)color=new Color32(152,167,174,255);
                    if(b.kind=="TurnLane" && (across<.12f || across>.88f))color=new Color32(255,193,77,255);
                    if(b.kind=="TravelLane" && Mathf.Abs(along)<5)
                    {
                        float side=Mathf.Abs(across-.5f);
                        if(side<.06f || along>0 && side<.28f*(1-along/5))color=new Color32(240,248,255,255);
                    }
                    if(i>0 && d*span/p.width<.65)
                    {
                        var prev=p.elements[i-1];
                        bool lanes=b.kind=="TravelLane" && prev.kind==b.kind;
                        if(lanes && b.direction!=prev.direction)color=new Color32(255,195,80,255);
                        else if(!lanes || Mathf.Repeat(v,7)<4)color=new Color32(230,239,246,255);
                    }
                    pixels[y*W+x]=color;
                    break;
                }
            }
            texture=new Texture2D(W,H,TextureFormat.RGBA32,true){filterMode=FilterMode.Trilinear,wrapMode=TextureWrapMode.Clamp};
            texture.SetPixels32(pixels);texture.Apply(true,true);
            thumbnails.Add(p,texture);
            return texture;
        }

        private void CatalogInfo(Profile p,Rect anchor,Rect drawer)
        {
            var counts=new Dictionary<(string,double),int>();
            foreach(var b in p.elements)
            {
                var key=(b.kind,b.width);
                counts.TryGetValue(key,out int n);counts[key]=n+1;
            }
            string info=NameOf(p)+"   ·   "+ProfileWidth(p.width)+" m";
            foreach(var item in counts)
                info+="\n"+BandName(item.Key.Item1)+"   "+item.Value+" × "+ProfileWidth(item.Key.Item2)+" m";
            float h=34+counts.Count*21;
            float y=drawer.y-h-5;
            if(y<6)y=drawer.y+6;
            float x=Mathf.Clamp(anchor.center.x-143,drawer.x,drawer.xMax-286);
            if(y>=drawer.y)x=anchor.center.x<drawer.center.x?drawer.xMax-286:drawer.x;
            Pill(new Rect(x,y,286,h),info);
        }
    }
}
