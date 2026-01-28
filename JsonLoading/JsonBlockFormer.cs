using UnityEngine;
using System.IO;

public class JsonBlockFormer : MonoBehaviour
{
    public static void OnLoad()
    {
        var BlockFolder = Path.Combine(GlobalData.BaseDataPath, "Blocks");
        if (!Directory.Exists(BlockFolder))
        {
            Directory.CreateDirectory(BlockFolder);
            return;
        }

        string[] PackData = Directory.GetFiles(BlockFolder, "*_Pack.json");
        {
            foreach (string JSONFile in PackData)
            {
                string FileData = File.ReadAllText(JSONFile);
                var Block = JsonUtility.FromJson<JsonBlock>(FileData);
                GlobalData.AddBlock(Block);
            }
        }
    }
}
