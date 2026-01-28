using UnityEngine;
using System;
using System.IO;
using Unity.Burst;
using Unity.Collections;
using System.Collections.Generic;
using System.Linq;

[Serializable]
public class JsonBlock : ISerializationCallbackReceiver
{
    public string TextureFileName;
    public string Name;
    public Texture2D Texture;
    public void OnAfterDeserialize()
    {
        TextureFileName = Path.Combine(GlobalData.BaseDataPath, "Textures", TextureFileName);
        Texture = new Texture2D(32, 32, TextureFormat.RGBA32, false);
        Texture.LoadImage(File.ReadAllBytes(TextureFileName));

        GlobalData.Textures.Add(new DataTypes.TextureData
        (
        new FixedString64Bytes(Name), 
        Texture, 
        GlobalData.Textures.Count()
        ));
    }
    public void OnBeforeSerialize()
    {
        return;
    }
}

[Serializable]
public struct JsonBiome
{
    public float MinHumidity;
    public float MaxHumidity;
    public float MinTemperature;
    public float MaxTemperature;
    public int MinYLevel;
    public int MaxYLevel;
    public FixedString64Bytes BiomeID;
    public int Weight;
    public FunctionPointer<SpawnConditionMethod> SpawnConditions;
}

[Serializable]
public struct ManagedJsonBiome : ISerializationCallbackReceiver
{
    public float MinHumidity;
    public float MaxHumidity;
    public float MinTemperature;
    public float MaxTemperature;
    public int MinYLevel;
    public int MaxYLevel;
    public string BiomeID;
    public int Weight;
    public List<string> Blocks;

    public void OnBeforeSerialize()
    {
        return;
    }

    public void OnAfterDeserialize()
    {
        return;
    }

    public JsonBiome ToUnmanaged()
    { 
        FixedString64Bytes FixedBiomeID = new FixedString64Bytes(this.BiomeID);
        foreach (var block in Blocks)
        {
            var TextureIndex = GlobalData.Textures.FirstOrDefault(x => x.Name == block);
            GlobalData.BiomeNameToLayers.Add(FixedBiomeID, (ushort)TextureIndex.Layer);
        }
        return new JsonBiome()
        {
            MinHumidity = this.MinHumidity,
            MaxHumidity = this.MaxHumidity,
            MinTemperature = this.MinTemperature,   
            MaxTemperature = this.MaxTemperature,
            MinYLevel = this.MinYLevel,
            MaxYLevel = this.MaxYLevel,
            BiomeID = new FixedString64Bytes(this.BiomeID),
            Weight = this.Weight,
            SpawnConditions = BurstCompiler.CompileFunctionPointer<SpawnConditionMethod>(BiomeDefault.SpawnCondition),
        };
    }
}

public class BlockTextureData
{
    public FixedString64Bytes Name;
    public Texture2D Texture;
    public int LayerIndex;

    public BlockTextureData(FixedString64Bytes Name, Texture2D Texture, int LayerIndex)
    {
        this.Texture = Texture;
        this.Name = Name;
        this.LayerIndex = LayerIndex;
    }
}