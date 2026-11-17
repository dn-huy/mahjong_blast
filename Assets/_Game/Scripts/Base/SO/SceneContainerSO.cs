using System;
using UnityEngine;

namespace Base
{
    [CreateAssetMenu(menuName = "Scriptable Objects/My Lib/Scene Container SO", fileName = "Scene Container SO")]
    public class SceneContainerSO : ScriptableObject
    {
        [SerializeField] SceneDictionary _sceneDictionary;
        public string GetSceneName(SceneEnum sceneEnum)
        {
            return _sceneDictionary[sceneEnum].SceneName;
        }
    }

    [Serializable]
    public class SceneDictionary : UnitySerializedDictionary<SceneEnum, SceneReference> { }
}
public enum SceneEnum
{
    Splash,
    Home,
    GamePlay,
}