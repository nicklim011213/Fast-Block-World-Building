using UnityEngine;
using Unity.Mathematics;
using Unity.Collections;

public static class DataTypes
{
    public struct TextureData
    {
        public Texture2D Texture;
        public FixedString64Bytes Name;
        public int Layer;

        public TextureData(FixedString64Bytes Name, Texture2D Texture, int Index)
        {
            this.Name = Name;
            this.Texture = Texture;
            this.Layer = Index;
        }
    }

    public struct BiomeSelectorData
    {
        public int3 WorldPos;
        public int3 ChunkPos;
    }
}
