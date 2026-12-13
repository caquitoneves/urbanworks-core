using System;
using System.IO;
using Urbanworks.Client;
using Urbanworks.Application;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;

namespace Urbanworks.Editor
{
    public static class Workspace
    {
        [MenuItem("Urbanworks/Rede/Salvar...")]
        private static void SaveRoads() => Transfer(true);

        [MenuItem("Urbanworks/Rede/Abrir...")]
        private static void OpenRoads() => Transfer(false);

        private static void Transfer(bool saving)
        {
            var view=UnityEngine.Object.FindFirstObjectByType<SketchView>();
            if(!EditorApplication.isPlaying || !view || !view.CanTransfer)
            {
                EditorUtility.DisplayDialog("Urbanworks","Entre em Play e encerre a ferramenta de desenho ou edição.","OK");
                return;
            }
            string directory=UnityEngine.Application.persistentDataPath;
            var path=saving ? EditorUtility.SaveFilePanel("Salvar rede",directory,"Urbanworks","uwr")
                            : EditorUtility.OpenFilePanel("Abrir rede",directory,"uwr");
            if(string.IsNullOrEmpty(path))return;
            try
            {
                if(saving)
                {
                    var data=view.SaveNetwork();
                    string temp=path+"."+Guid.NewGuid().ToString("N")+".tmp";
                    try
                    {
                        File.WriteAllBytes(temp,data);
                        if(File.Exists(path))File.Replace(temp,path,null);
                        else File.Move(temp,path);
                    }
                    finally { if(File.Exists(temp))File.Delete(temp); }
                }
                else
                {
                    if(new FileInfo(path).Length>Sketchbook.MaxFileBytes)
                        throw new InvalidDataException("Arquivo muito grande.");
                    if(!EditorUtility.DisplayDialog("Abrir rede","Substituir a rede da sessão e seu histórico?","Abrir","Cancelar"))return;
                    view.OpenNetwork(File.ReadAllBytes(path));
                }
            }
            catch(Exception ex)
            {
                EditorUtility.DisplayDialog("Urbanworks",ex.Message,"OK");
            }
        }

        [MenuItem("Urbanworks/Abrir laboratório viário")]
        public static void Open()
        {
            if(EditorApplication.isPlayingOrWillChangePlaymode)return;
            if(!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())return;
            const string path="Assets/Urbanworks/Urbanworks.unity";
            if(File.Exists(path))EditorSceneManager.OpenScene(path,OpenSceneMode.Single);
            else
            {
                var scene=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
                EditorSceneManager.SaveScene(scene,path);
            }
        }
    }
}
