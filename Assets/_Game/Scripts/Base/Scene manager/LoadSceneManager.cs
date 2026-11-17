using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using DG.Tweening;
using System;
using UnityEngine.Events;

namespace Base
{
    public class LoadSceneManager : MonoBehaviour
    {
        [SerializeField] SceneContainerSO _sceneContainerSO;
        [SerializeField] Canvas _canvas;
        [SerializeField] Image _black;
        Color _blackTransparent;
        SceneEnum _prevLoadedScene;
        private void Awake()
        {
            ActiveEnviroment(false);
            _blackTransparent = Color.black;
            _blackTransparent.a = 0;
        }
        void ActiveEnviroment(bool isActive)
        {
            _canvas.enabled = isActive;
            _black.gameObject.SetActive(isActive);
        }
        #region Load Scene
        public AsyncOperation LoadSceneAsync(SceneEnum scene, bool allowSceneActivation = true, LoadSceneMode mode = LoadSceneMode.Single)
        {
            try
            {
                _prevLoadedScene = scene;
                AsyncOperation async = SceneManager.LoadSceneAsync(_sceneContainerSO.GetSceneName(scene), mode);
                async.allowSceneActivation = allowSceneActivation;
                return async;
            }
            catch (Exception e)
            {
                Debug.LogError("Load scene failed with error\n" + e);
                return null;
            }
        }
        public void LoadSceneAsync(SceneEnum scene, UnityAction onCompleteCallback, LoadSceneMode mode = LoadSceneMode.Single)
        {
            try
            {
                _prevLoadedScene = scene;
                AsyncOperation async = SceneManager.LoadSceneAsync(_sceneContainerSO.GetSceneName(scene), mode);
                StartCoroutine(IE_AsyncOperationCallback(async, onCompleteCallback));
            }
            catch (Exception e)
            {
                Debug.LogError("Load scene failed with error\n" + e);
            }
        }
        public void LoadSceneAndUnloadPrevSceneAsync(SceneEnum scene, LoadSceneMode mode = LoadSceneMode.Single)
        {
            try
            {
                UnloadSceneAsync(_prevLoadedScene);
                LoadSceneAsync(scene, true, mode);
            }
            catch (Exception ex)
            {
                Debug.LogError("Action failed with error\n" + ex);
            }
        }
        public void LoadSceneFade(SceneEnum scene, UnityAction onCompleteCallback = null, float fadeTime = 0.3f)
        {
            _prevLoadedScene = scene;
            StartCoroutine(IE_LoadSceneFade(LoadSceneAsync(scene, false), onCompleteCallback, fadeTime));
        }
        IEnumerator IE_LoadSceneFade(AsyncOperation async, UnityAction onCompleteCallback, float fadeTime)
        {
            ActiveEnviroment(true);
            _black.color = _blackTransparent;
            _black.DOColor(Color.black, fadeTime);
            yield return new WaitForSeconds(fadeTime);

            async.allowSceneActivation = true;
            yield return new WaitUntil(() => async.isDone);
            onCompleteCallback?.Invoke();

            _black.DOColor(_blackTransparent, fadeTime);
            yield return new WaitForSeconds(fadeTime);

            ActiveEnviroment(false);
        }
        #endregion

        #region Unload Scene
        public AsyncOperation UnloadSceneAsync(SceneEnum scene, UnloadSceneOptions option = UnloadSceneOptions.None)
        {
            try
            {
                return SceneManager.UnloadSceneAsync(_sceneContainerSO.GetSceneName(scene), option);
            }
            catch (Exception e)
            {
                Debug.LogError("Unload scene failed with error\n" + e);
                return null;
            }
        }
        public void UnloadSceneAsync(SceneEnum scene, UnityAction callback, UnloadSceneOptions option = UnloadSceneOptions.None)
        {
            try
            {
                AsyncOperation async = SceneManager.UnloadSceneAsync(_sceneContainerSO.GetSceneName(scene), option);
                StartCoroutine(IE_AsyncOperationCallback(async, callback));
            }
            catch (Exception e)
            {
                Debug.LogError("Unload scene failed with error\n" + e);
            }
        }
        #endregion

        IEnumerator IE_AsyncOperationCallback(AsyncOperation async, UnityAction callback)
        {
            yield return new WaitUntil(() => async.isDone);
            callback?.Invoke();
        }
    }
}
