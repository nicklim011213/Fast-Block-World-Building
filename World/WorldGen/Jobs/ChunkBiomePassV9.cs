using System;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;
using Unity.Burst;

[BurstCompile(Debug = false, OptimizeFor = OptimizeFor.Performance, DisableSafetyChecks = true)]
public struct ChunkBiomePassV9 : IJobParallelFor
{
    public NativeArray<int> BlockTextureLayerMap;
    [ReadOnly]
    public NativeList<JsonBiome> BiomeList;
    public int3 ChunkPos;
    [ReadOnly]
    public NativeParallelMultiHashMap<FixedString64Bytes, int> BiomeNametoLayer;

    public void Execute(int BLockIndex)
    {
            if (BlockTextureLayerMap[BLockIndex] != -1)
            {
                SelectBiome(ChunkPos + IndexToPos(BLockIndex), BLockIndex);   
            }
    }

    public int3 IndexToPos(int BlockIndex)
    {
        int z = BlockIndex / (18 * 18);
        int Remain = BlockIndex % (18 * 18);
        int y = Remain / 18;
        int x = Remain % 18;
        return new int3(x,y,z);
    }

    public void SelectBiome(int3 BlockPos, int BlockIndex)
    {
        float Humidity = noise.cnoise(((float3)BlockPos + new float3(2341, 0, 8752)) * 1f/4096f);
        float Temperature = noise.cnoise((float3)BlockPos * 1f/4096f);

        float Selector = (noise.cnoise(BlockPos) + 1f) * 0.5f;
        float TotalWeight = 0f;
        int BiomeIndex = -1;

        var GenerationData = new DataTypes.BiomeSelectorData();

        for (int BiomeListIndex = 0; BiomeListIndex != BiomeList.Length; BiomeListIndex++)
        {
            GenerationData.WorldPos = BlockPos;
            GenerationData.ChunkPos = new int3(BlockPos / 16);
            var CurrentBiome = BiomeList[BiomeListIndex];

            if (!HeightValid(BlockPos.y, CurrentBiome)) continue;
            if (!HumidityValid(Humidity, CurrentBiome)) continue;
            if (!TemperatureValid(Temperature, CurrentBiome)) continue;
            if (!CurrentBiome.SpawnConditions.Invoke(ref GenerationData)) continue;

            TotalWeight += CurrentBiome.Weight;
            if (BiomeIndex == -1 && Selector * TotalWeight <= CurrentBiome.Weight)
            {
                BiomeIndex = BiomeListIndex;
            }
        }

        BlockEvaulator(BiomeList[BiomeIndex], BlockIndex);
    }

    public void BlockEvaulator(JsonBiome biome, int BlockIndex)
    {
        // TODO: Add selection logic to blocks dont just blindly pick the first block a biome can spawn
        var Values = BiomeNametoLayer.GetValuesForKey(biome.BiomeID);
        Values.MoveNext();
        BlockTextureLayerMap[BlockIndex] = Values.Current;
    }

    public bool HeightValid(int Height, JsonBiome biome)
    {
        if (Height <= biome.MaxYLevel && Height >= biome.MinYLevel)
        {
            return true;
        }
        return false;
    }
    public bool TemperatureValid(float Temp, JsonBiome biome)
    {
        if (Temp >= biome.MinTemperature - 0.1f && Temp <= biome.MaxTemperature + 0.1f)
        {
            return true;
        }
        return false;
    }
    public bool HumidityValid(float Humidity, JsonBiome biome)
    {
        if (Humidity >= biome.MinHumidity - 0.1f && Humidity <= biome.MaxHumidity + 0.1f)
        {
            return true;
        }
        return false;
    }
    public bool ExtraCondition(JsonBiome biome, ref DataTypes.BiomeSelectorData GenerationData)
    {
        return biome.SpawnConditions.Invoke(ref GenerationData);
    }
}

