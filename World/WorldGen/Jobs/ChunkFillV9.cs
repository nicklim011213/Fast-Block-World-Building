using System;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;
using Unity.Burst;
using UnityEditor.ShaderGraph.Internal;

[BurstCompile(Debug = false, OptimizeFor = OptimizeFor.Performance, DisableSafetyChecks = true)]
public struct ChunkFillPassV9 : IJobParallelFor
{
    public float MountainNoisePeriod;
    public float HighlandNoisePeriod;
    public float MoundNoisePeriod;
    public float HillyNoisePeriod;
    public float DetailNoisePeriod;
    public NativeArray<int> BlockIDs;
    public int3 WorldPos;
    public void Execute(int BlockIndex)
    {
        int3 ChunkPos = IndexToPos(BlockIndex);
        int3 GlobalPos = new int3
        {
            x = ChunkPos.x + WorldPos.x,
            y = ChunkPos.y + WorldPos.y,
            z = ChunkPos.z + WorldPos.z
        };
        EvaluateBlock(GlobalPos, BlockIndex);
    }

    public void EvaluateBlock(int3 Pos, int BlockArrayIndex)
    {
        float Amplitude = 1f;
        float Frequency = 1f;
        float noisevalue = 0.0f;
        float MaxAmplitude = 0.0f;
        for (int i = 0; i != 5; ++i)
        {
            float octavenoise = noise.snoise(new float2(Pos.x + 101, Pos.z + 113) * (Frequency * 1/128f));
            noisevalue += octavenoise * Amplitude; 
            MaxAmplitude += Amplitude;

            Frequency *= 0.5f;
            Amplitude *= 2;
        }

        noisevalue = (noisevalue / MaxAmplitude + 1f) * 0.5f;
        noisevalue = math.pow(noisevalue, 3.2f);
        noisevalue = math.saturate(noisevalue * 1.65f);
        noisevalue *= 191f;

        if (Pos.y <= (noisevalue + 64f))
        {
            BlockIDs[BlockArrayIndex] = 1;
        }
        else
        {
            BlockIDs[BlockArrayIndex] = -1;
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
}
