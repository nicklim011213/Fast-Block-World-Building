using System.Collections;
using UnityEngine;

public class StressTester : MonoBehaviour
{
    [Header("Grid Dimensions")]
    public int sizeX = 5;
    public int sizeY = 5;
    public int sizeZ = 5;

    [Header("Spacing")]
    public float spacing = 16f;   // N units apart

    [Header("Prefab")]
    public GameObject cubePrefab;

    void Start()
    {
        StartCoroutine(GenerateGrid());
    }

    IEnumerator GenerateGrid()
    {
        for (int x = 0; x < sizeX; x++)
        {
            for (int y = 0; y < sizeY; y++)
            {
                for (int z = 0; z < sizeZ; z++)
                {
                    Vector3 position = new Vector3(
                        x * spacing,
                        y * spacing,
                        z * spacing
                    );

                    Instantiate(cubePrefab, position, Quaternion.identity, this.transform);
                    yield return null;
                }
            }
        }
    }
}
