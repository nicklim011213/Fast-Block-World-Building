using UnityEngine;

// Honestly this code is just here to shut the unity editor up about memory leaks.
// There is nativecontainers that are static and exist for the entire session, therefore they "Leak"
public class GlobalDataLifetime : MonoBehaviour
{
    void OnDestroy()
    {
        GlobalData.BiomeNameToLayers.Dispose();
    }
}
