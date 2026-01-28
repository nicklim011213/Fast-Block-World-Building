using UnityEngine;

public class MainJsonLoader : MonoBehaviour
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    public static void Init()
    {
        GlobalData.Init();
        JsonBlockFormer.OnLoad();
        JsonBiomeFormer.OnLoad();
        GlobalData.FinalizeArray();
    }
}
