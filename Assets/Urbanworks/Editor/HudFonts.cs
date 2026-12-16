using UnityEditor;
using UnityEngine;
using UnityEngine.TextCore.LowLevel;
using UnityEngine.TextCore.Text;

namespace Urbanworks.Editor
{
    // Gera os FontAssets SDF do HUD a partir dos pesos estáticos do Figtree (OFL).
    // SDF permite o contorno animável usado no estado ativo e o Bold verdadeiro
    // via tabela de pesos (o Figtree.ttf variável abria no peso padrão, Light 300).
    public static class HudFonts
    {
        private const string Folder="Assets/Urbanworks/Client/Resources/UrbanHud/";

        [MenuItem("Urbanworks/HUD/Gerar fontes SDF")]
        public static void Generate()
        {
            var regular=Make("Regular");
            Make("Medium");
            var semibold=Make("SemiBold");
            var bold=Make("Bold");
            var so=new SerializedObject(regular);
            var table=so.FindProperty("m_FontWeightTable");
            if(table!=null && table.arraySize>7)
            {
                table.GetArrayElementAtIndex(6).FindPropertyRelative("regularTypeface").objectReferenceValue=semibold;
                table.GetArrayElementAtIndex(7).FindPropertyRelative("regularTypeface").objectReferenceValue=bold;
                so.ApplyModifiedPropertiesWithoutUndo();
            }
            AssetDatabase.SaveAssets();
            Debug.Log("HUDFONTS gerado; tabela de pesos="+(table!=null?table.arraySize:-1));
        }

        private static FontAsset Make(string weight)
        {
            var font=AssetDatabase.LoadAssetAtPath<Font>(Folder+"Figtree-"+weight+".ttf");
            string path=Folder+"Figtree-"+weight+" SDF.asset";
            var existing=AssetDatabase.LoadAssetAtPath<FontAsset>(path);
            if(existing!=null)return existing;
            var asset=FontAsset.CreateFontAsset(font,90,9,GlyphRenderMode.SDFAA,1024,1024,AtlasPopulationMode.Dynamic,true);
            asset.name="Figtree-"+weight+" SDF";
            AssetDatabase.CreateAsset(asset,path);
            var atlas=asset.atlasTextures[0];
            atlas.name=asset.name+" Atlas";
            AssetDatabase.AddObjectToAsset(atlas,asset);
            asset.material.name=asset.name+" Material";
            AssetDatabase.AddObjectToAsset(asset.material,asset);
            EditorUtility.SetDirty(asset);
            return asset;
        }
    }
}
