using System;
using System.IO;
using Urbanworks.Application;

namespace Urbanworks.Client
{
    // Caminhos de persistência do HUD e do editor.
    // Os ganchos do editor devem sobreviver ao Play sem recarga de domínio.
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
    public static class NetworkFile
    {
        // Ganchos do editor (Workspace). Sem eles, o jogo usa o caminho padrão.
        public static Func<bool,string> PickPath;

        public static string DefaultPath=>Path.Combine(UnityEngine.Application.persistentDataPath,"Urbanworks.uws");
        public static string DefaultOpenPath=>File.Exists(DefaultPath)?DefaultPath:
            Path.Combine(UnityEngine.Application.persistentDataPath,"Urbanworks.uwr");

        public static byte[] ReadChecked(string path)=>Sketchbook.ReadTerritoryFile(path);
    }
}
