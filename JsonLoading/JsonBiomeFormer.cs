using UnityEngine;
using System.IO;
using Unity.VisualScripting;

public class JsonBiomeFormer : MonoBehaviour
{
    public static void OnLoad()
    {
        var BiomeFolder = Path.Combine(GlobalData.BaseDataPath, "Biomes");
        if (!Directory.Exists(BiomeFolder))
        {
            Directory.CreateDirectory(BiomeFolder);
            return;
        }

        string[] PackData = Directory.GetFiles(BiomeFolder, "*_Pack.json");
        {
            foreach (string JSONFile in PackData)
            {
                string FileData = File.ReadAllText(JSONFile);
                var Biome = JsonUtility.FromJson<ManagedJsonBiome>(FileData);
                GlobalData.AddBiome(Biome.ToUnmanaged());
            }
        }
    }
}
