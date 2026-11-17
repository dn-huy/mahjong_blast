using UnityEngine;

public class LoadObjectEditor
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    public static void LoadObject()
    {
        Object.Instantiate(Resources.Load("Global Object"));
        Object.Instantiate(Resources.Load("Sound Manager"));
    }
}
