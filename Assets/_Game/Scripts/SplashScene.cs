using UnityEngine;

public class SplashScene : MonoBehaviour
{
    private void Start()
    {
        Application.targetFrameRate = 60;
        GlobalObject.instance.loadSceneManager.LoadSceneAsync(SceneEnum.Home);
    }
}
