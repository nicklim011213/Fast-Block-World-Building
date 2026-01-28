using System.IO;
using System.Collections.Generic;
using Unity.Collections;
using UnityEngine;
using Unity.Burst;

public static class GlobalData
{
    public static List<DataTypes.TextureData> Textures = new List<DataTypes.TextureData>();
    public static Texture2DArray FinalArray;
    public static NativeParallelMultiHashMap<FixedString64Bytes, int> BiomeNameToLayers;
    public static Dictionary<string, JsonBlock> LoadedBlocks = new Dictionary<string, JsonBlock>();
    public static Dictionary<FixedString64Bytes, JsonBiome> LoadedBiomes = new Dictionary<FixedString64Bytes, JsonBiome>();

    public static void FinalizeArray()
    {
        FinalArray = new Texture2DArray(192, 32, Textures.Count, Textures[0].Texture.format, true);
        int Layer = 0;
        foreach (var TextureDataEntry in Textures)
        {
            FinalArray.SetPixels(TextureDataEntry.Texture.GetPixels(0), Layer);
            Layer++;
        }
        FinalArray.Apply();
    }

    public static void AddBiome(JsonBiome Biome)
    {
        LoadedBiomes.Add(Biome.BiomeID, Biome);
    }

    public static void AddBlock(JsonBlock Block)
    {
        LoadedBlocks.Add(Block.Name, Block);
    }

    public static void Init()
    {
        BiomeNameToLayers = new NativeParallelMultiHashMap<FixedString64Bytes, int>(10000, Allocator.Persistent);
    }

    public static string BaseDataPath = Path.Combine(Path.GetDirectoryName(Application.dataPath), "CustomData");
}

public delegate bool SpawnConditionMethod(ref DataTypes.BiomeSelectorData SpawnConditionData);
[BurstCompile(Debug = false, OptimizeFor = OptimizeFor.Performance, DisableSafetyChecks = true)]
public class BiomeDefault
{
    [BurstCompile(Debug = false, OptimizeFor = OptimizeFor.Performance, DisableSafetyChecks = true)]
    public static bool SpawnCondition(ref DataTypes.BiomeSelectorData SpawnConditionData)
    {
        return true;
    }
}
