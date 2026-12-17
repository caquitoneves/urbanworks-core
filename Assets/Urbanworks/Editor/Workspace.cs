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
        // O HUD usa os mesmos diálogos do menu quando roda no editor.
        [InitializeOnLoadMethod]
        private static void HudHooks()
        {
            NetworkFile.PickPath=saving=>saving?
                EditorUtility.SaveFilePanel("Salvar cidade",UnityEngine.Application.persistentDataPath,"Urbanworks","uws"):
                EditorUtility.OpenFilePanel("Abrir cidade ou rede legada",UnityEngine.Application.persistentDataPath,"");
        }

        [MenuItem("Urbanworks/Rede/Salvar...")]
        private static void SaveRoads() => Transfer(true);

        [MenuItem("Urbanworks/Rede/Abrir...")]
        private static void OpenRoads() => Transfer(false);

        private static void Transfer(bool saving)
        {
            var view=UnityEngine.Object.FindAnyObjectByType<SketchView>();
            if(!EditorApplication.isPlaying || !view || !view.CanTransfer)
            {
                EditorUtility.DisplayDialog("Urbanworks","Entre em Play e encerre a ferramenta de desenho ou edição.","OK");
                return;
            }
            string directory=UnityEngine.Application.persistentDataPath;
            var path=saving ? EditorUtility.SaveFilePanel("Salvar cidade",directory,"Urbanworks","uws")
                            : EditorUtility.OpenFilePanel("Abrir cidade ou rede legada",directory,"");
            if(string.IsNullOrEmpty(path))return;
            try
            {
                if(saving)view.SaveTerritoryFile(path);
                else
                {
                    var bytes=NetworkFile.ReadChecked(path);
                    if(!EditorUtility.DisplayDialog("Abrir cidade","Substituir a cidade da sessão e seu histórico?","Abrir","Cancelar"))return;
                    view.OpenNetwork(bytes);
                }
            }
            catch(Exception ex)
            {
                EditorUtility.DisplayDialog("Urbanworks",ex.Message,"OK");
            }
        }

        public static void PlayRoadExamples()
        {
            EditorApplication.delayCall+=()=>
            {
                if(EditorApplication.isPlayingOrWillChangePlaymode ||
                    !EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())return;
                EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
                EditorApplication.EnterPlaymode();
            };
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
