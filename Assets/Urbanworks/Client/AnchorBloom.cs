using UnityEngine;

namespace Urbanworks.Client
{
    [DisallowMultipleComponent]
    internal sealed class AnchorBloom : MonoBehaviour
    {
        private static readonly int Bloom = Shader.PropertyToID("_Bloom");
        private Material material;
        private RenderTexture first;
        private RenderTexture second;
        private int visibleFrame = -1;

        public void MarkVisible() => visibleFrame = Time.frameCount;

        private void OnRenderImage(RenderTexture source,RenderTexture destination)
        {
            if(visibleFrame!=Time.frameCount || !SystemInfo.SupportsRenderTextureFormat(RenderTextureFormat.ARGBHalf))
            {
                Graphics.Blit(source,destination);
                return;
            }

            if(!material)material=new Material(Resources.Load<Shader>("AnchorBloom"));
            int width=Mathf.Max(1,source.width/2);
            int height=Mathf.Max(1,source.height/2);
            if(!first || first.width!=width || first.height!=height)
            {
                ReleaseBuffers();
                first=CreateBuffer(width,height);
                second=CreateBuffer(width,height);
            }

            Graphics.Blit(source,first,material,0);
            Graphics.Blit(first,second,material,1);
            Graphics.Blit(second,first,material,2);
            material.SetTexture(Bloom,first);
            Graphics.Blit(source,destination,material,3);
        }

        private static RenderTexture CreateBuffer(int width,int height)
        {
            var result=new RenderTexture(width,height,0,RenderTextureFormat.ARGBHalf)
                { name="Anchor bloom",filterMode=FilterMode.Bilinear,wrapMode=TextureWrapMode.Clamp };
            result.Create();
            return result;
        }

        private void ReleaseBuffers()
        {
            if(first){first.Release();Destroy(first);}
            if(second){second.Release();Destroy(second);}
        }

        private void OnDestroy()
        {
            ReleaseBuffers();
            if(material)Destroy(material);
        }
    }
}
