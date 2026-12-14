using System;
using System.IO;
using Urbanworks.Application;

namespace Urbanworks.Client
{
    // Único caminho de gravação e leitura de arquivos de rede (UWR1), usado pelo HUD
    // e pelo menu do editor. A escrita é atômica: arquivo temporário e substituição.
    // Os ganchos do editor devem sobreviver ao Play sem recarga de domínio.
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
    public static class NetworkFile
    {
        // Ganchos do editor (Workspace). Sem eles, o jogo usa o caminho padrão.
        public static Func<bool,string> PickPath;

        public static string DefaultPath=>Path.Combine(UnityEngine.Application.persistentDataPath,"Urbanworks.uwr");

        public static void WriteAtomic(string path,byte[] data)
        {
            string temp=path+"."+Guid.NewGuid().ToString("N")+".tmp";
            try
            {
                File.WriteAllBytes(temp,data);
                if(File.Exists(path))File.Replace(temp,path,null);
                else File.Move(temp,path);
            }
            finally { if(File.Exists(temp))File.Delete(temp); }
        }

        public static byte[] ReadChecked(string path)
        {
            if(new FileInfo(path).Length>Sketchbook.MaxFileBytes)
                throw new InvalidDataException("Arquivo muito grande.");
            return File.ReadAllBytes(path);
        }
    }
}
