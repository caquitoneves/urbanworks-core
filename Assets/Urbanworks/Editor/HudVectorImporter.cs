using UnityEditor;
using Unity.VectorGraphics.Editor;

namespace Urbanworks.Editor
{
    internal sealed class HudVectorImporter : AssetPostprocessor
    {
        private void OnPreprocessAsset()
        {
            if(assetPath.StartsWith("Assets/Urbanworks/Client/UI/Resources/Urbanworks/") &&
               assetImporter is SVGImporter svg)
            {
                svg.SvgType=SVGType.VectorImage;
            }
        }
    }
}
