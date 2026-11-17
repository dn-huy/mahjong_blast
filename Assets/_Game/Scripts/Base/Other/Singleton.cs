using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Base
{
    public abstract class Singleton<T> : MonoBehaviour where T : MonoBehaviour
    {
        public static T instance { get; private set; }
        [SerializeField] bool _dontDestroyOnload;
        protected virtual void Awake()
        {
            if (instance != null)
            {
                Destroy(gameObject);
                return;
            }
            instance = this as T;
            if (_dontDestroyOnload)
                DontDestroyOnLoad(gameObject);
            OnAwake();
        }
        protected virtual void OnAwake()
        {

        }
    }
}
