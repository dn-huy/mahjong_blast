using Base.Helper;
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

namespace Base
{
    public class UIManager : Singleton<UIManager>
    {
        Dictionary<string, UIPanelBase> _panelDictionary;
        [SerializeField] Camera _cameraUI;
        List<UIPanelBase> _activePanelCameraList = new();
        List<UIPanelBase> _activePanelOverlayList = new();
        [SerializeField] UIPanelBase[] _panelPrefabList;
        protected override void Awake()
        {
            base.Awake();
            _panelDictionary = new Dictionary<string, UIPanelBase>();
            for (int i = 0; i < transform.childCount; i++)
            {
                if (transform.GetChild(i).TryGetComponent(out UIPanelBase panel))
                {
                    if (_panelDictionary.ContainsKey(GetPanelKey(panel)) == false)
                    {
                        _panelDictionary.Add(GetPanelKey(panel), panel);
                        AddActivePanel(panel);
                    }
                    else
                        Debug.LogWarning(GetPanelKey(panel) + "has been register !");
                }
            }
        }
        Camera GetCameraUI()
        {
            if (_cameraUI != null)
                return _cameraUI;
            return Camera.main;
        }
        public void SetCameraUI(Camera camera)
        {
            _cameraUI = camera;
            foreach (UIPanelBase panel in _panelDictionary.Values)
            {
                if (panel.renderMode == RenderMode.ScreenSpaceCamera)
                    panel.SetCanvas(_cameraUI);
            }
        }
        string GetPanelKey(UIPanelBase panel)
        {
            return panel.GetType().ToString();
        }
        string GetPanelKey<T>() where T : UIPanelBase
        {
            return typeof(T).ToString();
        }
        void AddActivePanel(UIPanelBase panel)
        {
            if (panel.renderMode == RenderMode.ScreenSpaceOverlay)
            {
                if (_activePanelOverlayList.Count == 0)
                    panel.SetCanvas(0);
                else
                    panel.SetCanvas(_activePanelOverlayList[_activePanelOverlayList.Count - 1].sortingOrder + 1);
                if (_activePanelOverlayList.Contains(panel) == false)
                    _activePanelOverlayList.Add(panel);
            }
            else
            {
                if (_activePanelCameraList.Count == 0)
                    panel.SetCanvas(GetCameraUI(), 100, SortingLayerHelper.UI, 0);
                else
                    panel.SetCanvas(GetCameraUI(), 100, SortingLayerHelper.UI, _activePanelCameraList[_activePanelCameraList.Count - 1].sortingOrder + 1);
                if (_activePanelCameraList.Contains(panel) == false)
                    _activePanelCameraList.Add(panel);
            }
        }
        void RemoveActivePanel(UIPanelBase panel)
        {
            if (panel.renderMode == RenderMode.ScreenSpaceOverlay)
                _activePanelOverlayList.Remove(panel);
            else
                _activePanelCameraList.Remove(panel);
        }
        public T Hide<T>(UnityAction callBack = null) where T : UIPanelBase
        {
            if (_panelDictionary.ContainsKey(GetPanelKey<T>()))
            {
                T panel = _panelDictionary[GetPanelKey<T>()] as T;
                panel.Hide(callBack);
                RemoveActivePanel(panel);
                return panel;
            }
            else
            {
                Debug.LogWarning(GetPanelKey<T>() + "not register");
                return null;
            }
        }

        public T Show<T>(UnityAction callBack = null) where T : UIPanelBase
        {
            T panel = Get<T>();
            if (panel != null)
            {
                panel.Show(callBack);
                AddActivePanel(panel);
            }
            else
            {
                Debug.LogWarning(typeof(T).ToString() + " not register");
            }
            return panel;
        }

        public T Get<T>() where T : UIPanelBase
        {
            UIPanelBase panel;
            if (_panelDictionary.TryGetValue(GetPanelKey<T>(), out panel))
                return panel as T;
            panel = CreatePanel<T>();
            return panel as T;
        }
        T CreatePanel<T>() where T : UIPanelBase
        {
            foreach (UIPanelBase prefab in _panelPrefabList)
            {
                if (prefab is T)
                {
                    UIPanelBase panel = Instantiate(prefab, transform);
                    panel.gameObject.SetActive(false);
                    _panelDictionary.Add(GetPanelKey(panel), panel);
                    return panel as T;
                }
            }
            return null;
        }
        public void HideAll(bool hideImmediately = true)
        {
            if (hideImmediately)
                foreach (UIPanelBase panel in _panelDictionary.Values)
                {
                    panel.gameObject.SetActive(false);
                    RemoveActivePanel(panel);
                }
            else
                foreach (UIPanelBase panel in _panelDictionary.Values)
                {
                    panel.Hide();
                    RemoveActivePanel(panel);
                }
        }
        public void DestroyPanel<T>() where T : UIPanelBase
        {
            if (_panelDictionary.ContainsKey(GetPanelKey<T>()))
            {
                T panel = _panelDictionary[GetPanelKey<T>()] as T;
                _panelDictionary.Remove(GetPanelKey<T>());
                RemoveActivePanel(panel);
                Destroy(panel.gameObject);
                _panelDictionary.TrimExcess();
            }
        }
    }
}
