using UnityEngine;

public class HomeManager : MonoBehaviour
{
    static bool FirstOpen = true;
    private void Awake()
    {
        if (FirstOpen)
        {
            FirstOpen = false;
            GlobalObject.instance.loadingScreen.ShowFirstLoad(null);
        }
    }
}
