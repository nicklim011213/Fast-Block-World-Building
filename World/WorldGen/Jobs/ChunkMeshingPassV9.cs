using System;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;
using Unity.Burst;
using UnityEngine.TextCore;

[BurstCompile(Debug = false, OptimizeFor = OptimizeFor.Performance, DisableSafetyChecks = true)]
public struct ChunkMeshingPassV9 : IJob
{
    public NativeList<float3> VertexList;
    public NativeList<int> TriangleIndexList;
    public NativeList<float4> UVList;
    public NativeList<byte> NormalList;
    public NativeArray<int> BlockIDs;
    public int3 ChunkPos;

    public void Execute()
    {
        for (int i = 0; i != BlockIDs.Length; i++)
        {
            int3 LocalChunkPos = IndexToPos(i);
            if (!(LocalChunkPos.x == 0 || LocalChunkPos.y == 0 || LocalChunkPos.z == 0 || LocalChunkPos.x == 17 || LocalChunkPos.y == 17 || LocalChunkPos.z == 17))
            {
                GenerateData(i, LocalChunkPos, ChunkPos);
            }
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

    public int PosToIndex(int3 Pos)
    {
        return (Pos.z * 18 * 18) + (Pos.y * 18) + Pos.x;
    }

    public void GenerateData(int Index, int3 LocalChunkPos, int3 ChunkPos)
    {
        int3 LocalChunkVertexOffset = LocalChunkPos - 1;

        if (BlockIDs[Index] == -1)
        {
            return;
        }

        Span<int> Neighbors = stackalloc int[6];
        Neighbors[0] = Index - 1;
        Neighbors[1] = Index + 1;
        Neighbors[2] = Index - 18;
        Neighbors[3] = Index + 18;
        Neighbors[4] = Index - (18 * 18);
        Neighbors[5] = Index + (18 * 18);

        for (int Face = 0; Face != 6; Face++)
        {
            int OccluderBlock = Neighbors[Face];
            if (BlockIDs[OccluderBlock] == -1)
            {
                for (int i = (Face * 4); i != ((Face + 1) * 4); ++i)
                {
                    VertexList.Add(ModelData.CubeVertices[i] + LocalChunkVertexOffset);
                }

                int VertexListOffset = VertexList.Length - 4;
                TriangleIndexList.Add(VertexListOffset + 0);
                TriangleIndexList.Add(VertexListOffset + 1);
                TriangleIndexList.Add(VertexListOffset + 3);

                TriangleIndexList.Add(VertexListOffset + 1);
                TriangleIndexList.Add(VertexListOffset + 2);
                TriangleIndexList.Add(VertexListOffset + 3);


                float TextInset = 0.5f / (6f * 32f);
                float XStart = (Face * 1f/6f) + TextInset;
                float XEnd = XStart + 1f/6f;
                UVList.Add(new float4(XStart, 0f, 0f, BlockIDs[Index]));
                UVList.Add(new float4(XStart, 1f, 0f, BlockIDs[Index]));
                UVList.Add(new float4(XEnd, 1f, 0f, BlockIDs[Index]));
                UVList.Add(new float4(XEnd, 0f, 0f, BlockIDs[Index]));
            }
        }
    }
}

