using UnityEngine;
using Unity.Mathematics;

public class ModelData : MonoBehaviour
{
    public static readonly int3[] CubeVertices = new int3[24]
    {
        // ---- -X (left)
        new int3(0, 0, 1), // bottom-left
        new int3(0, 1, 1), // top-left
        new int3(0, 1, 0), // top-right
        new int3(0, 0, 0), // bottom-right

        // ---- +X (right)
        new int3(1, 0, 0), // bottom-left
        new int3(1, 1, 0), // top-left
        new int3(1, 1, 1), // top-right
        new int3(1, 0, 1), // bottom-right

        // ---- -Y (bottom)
        new int3(0, 0, 0), // bottom-left
        new int3(1, 0, 0), // top-left
        new int3(1, 0, 1), // top-right
        new int3(0, 0, 1), // bottom-right

        // ---- +Y (top)
        new int3(0, 1, 1), // bottom-left
        new int3(1, 1, 1), // top-left
        new int3(1, 1, 0), // top-right
        new int3(0, 1, 0), // bottom-right

        // ---- -Z (back)
        new int3(0, 0, 0), // bottom-left
        new int3(0, 1, 0), // top-left
        new int3(1, 1, 0), // top-right
        new int3(1, 0, 0), // bottom-right

        // ---- +Z (front)
        new int3(1, 0, 1), // bottom-left
        new int3(1, 1, 1), // top-left
        new int3(0, 1, 1), // top-right
        new int3(0, 0, 1), // bottom-right
    };
}
