using System.Collections;
using UnityEngine;
using Unity.Mathematics;
using Unity.Collections;
using Unity.Jobs;
using UnityEngine.Rendering;
using System.Diagnostics;

public class ChunkPipeline : MonoBehaviour
{
    public Material mat;
    public Shader shader;
    void Start()
    {
        StartCoroutine(StartChunkGen());
    }
    public IEnumerator StartChunkGen()
    {
        var SW = new Stopwatch();
        SW.Start();
        //
        // Phase 1: Mapping Block Fill
        //
        NativeArray<int> BlockFillMap = new NativeArray<int>(18 * 18 * 18, Allocator.Persistent);
        var Job = new ChunkFillPassV9()
        {
            BlockIDs = BlockFillMap,
            DetailNoisePeriod = 1f/128f,
            HillyNoisePeriod = 1f/128f,
            MoundNoisePeriod = 1f/256f,
            HighlandNoisePeriod = 1f/512f,
            MountainNoisePeriod = 1f/256f,
            WorldPos = new int3((int)transform.position.x, (int)transform.position.y, (int)transform.position.z),
        };
        //
        // Phase 2: Mapping Biomes
        //
        NativeList<JsonBiome> Biomes = new NativeList<JsonBiome>(Allocator.Persistent);
        foreach (var Biome in GlobalData.LoadedBiomes.Values)
        {
            Biomes.Add(Biome);
        }
        var Job2 = new ChunkBiomePassV9()
        {
            BlockTextureLayerMap = BlockFillMap,
            BiomeList = Biomes,
            ChunkPos = new int3((int)transform.position.x, (int)transform.position.y, (int)transform.position.z),
            BiomeNametoLayer = GlobalData.BiomeNameToLayers
        };
        //
        // Phase 3: Meshing Chunk
        //
        NativeList<float3> In_VertexList = new NativeList<float3>(Allocator.Persistent);
        NativeList<int> In_TriangleIndexList = new NativeList<int>(Allocator.Persistent);
        NativeList<float4> In_UVList = new NativeList<float4>(Allocator.Persistent);
        NativeList<byte> In_NormalList = new NativeList<byte>(Allocator.Persistent);
        var Job3 = new ChunkMeshingPassV9()
        {
            VertexList = In_VertexList,
            TriangleIndexList = In_TriangleIndexList,
            UVList = In_UVList,
            NormalList = In_NormalList,
            BlockIDs = BlockFillMap,
        };
        //
        // Phase 4 Running
        //
        var FillJob = Job.Schedule(18*18*18, 64);
        var BiomeJob = Job2.Schedule(BlockFillMap.Length, 64, FillJob);
        var MeshingJob = Job3.Schedule(BiomeJob);
        MeshingJob.Complete();
        //
        // Phase 5: Main Mesh
        //
        Mesh mesh = new Mesh();
        mesh.indexFormat = IndexFormat.UInt32;
        mat.shader = shader;
        mat.SetTexture("_TextureArray", GlobalData.FinalArray);
        transform.GetComponent<MeshFilter>().mesh = mesh;
        transform.GetComponent<MeshRenderer>().material = mat;
        mesh.SetVertices(In_VertexList.AsArray());
        mesh.SetIndices(In_TriangleIndexList.AsArray(), MeshTopology.Triangles, 0);
        mesh.SetUVs(0, In_UVList.AsArray());
        mesh.RecalculateBounds();
        mesh.RecalculateNormals();
        //
        // Phase 5: Cleanup
        //
        In_VertexList.Dispose();
        In_TriangleIndexList.Dispose();
        In_UVList.Dispose();
        In_NormalList.Dispose();
        BlockFillMap.Dispose();
        Biomes.Dispose();

        SW.Stop();
        UnityEngine.Debug.Log("Chunk took:" + SW.ElapsedMilliseconds + " Milliseconds");

        yield return null;
    }
}
