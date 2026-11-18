using DG.Tweening;
using System;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UIElements;

namespace Base.Helper
{
    sealed public class TagHelper
    {
        public const string UNTAGGED = "Untagged";
        public const string RESPAWN = "Respawn";
        public const string FINISH = "Finish";
        public const string EDITOR_ONLY = "EditorOnly";
        public const string MAIN_CAMERA = "MainCamera";
        public const string PLAYER = "Player";
        public const string GAME_CONTROLLER = "GameController";
    }

    sealed public class LayerHelper
    {
        public const string DEFAULT = "Default";
        public const string TRANSPARENT_FX = "Transparent FX";
        public const string IGNORE_RAYCAST = "Ignore Raycast";
        public const string WATER = "Water";
        public const string UI = "UI";
        public const string CARD = "Card";

        /// <summary>
        /// Return layer mask created from the layer index.
        /// </summary>
        public static int GetMask(int layer)
        {
            string layerName = LayerMask.LayerToName(layer);
            return LayerMask.GetMask(layerName);
        }
        /// <summary>
        /// Return layer mask created from the layerNames.
        /// </summary>
        public static int GetMask(string layerName)
        {
            return LayerMask.GetMask(layerName);
        }
        public static bool CompareLayer(int layerIndex, string layerName)
        {
            return LayerMask.NameToLayer(layerName) == layerIndex;
        }
    }

    sealed public class SortingLayerHelper
    {
        public const string DEFAULT = "Default";
        public const string BACKGROUND = "Background";
        public const string FX = "FX";
        public const string UI = "UI";
        public const string FX_UI = "FX UI";
        public const string PENDING = "Pending";

        public static string GetSortingLayerName(SortingLayerEnum sortingLayer)
        {
            switch (sortingLayer)
            {
                default:
                case SortingLayerEnum.DEFAULT:
                    return DEFAULT;
                case SortingLayerEnum.BACKGROUND:
                    return BACKGROUND;
                case SortingLayerEnum.FX:
                    return FX;
                case SortingLayerEnum.UI:
                    return UI;
                case SortingLayerEnum.FX_UI:
                    return FX_UI;
                case SortingLayerEnum.PENDING:
                    return PENDING;
            }
        }
    }

    sealed public class UIHelper
    {
        static bool _canInteractUI = true;
        public static bool SingleInteractUI(UnityAction callback, bool playEffect = true)
        {
            if (_canInteractUI)
            {
                _canInteractUI = false;
                if (playEffect)
                    PlayButtonSFXAndHaptic();

                try
                {
                    callback?.Invoke();
                }
                catch (Exception e)
                {
                    Debug.LogException(e);
                }
                _canInteractUI = true;
            }
            return _canInteractUI;
        }
        public static bool SingleInteractUI(Transform buttonScale, UnityAction callback, bool playEffect = true)
        {
            if (_canInteractUI)
            {
                _canInteractUI = false;
                if (playEffect)
                    PlayButtonSFXAndHaptic();

                try
                {
                    buttonScale.DOKill();
                    buttonScale.localScale = Vector3.one;
                    buttonScale.DOScale(1.2f, 0.15f).SetLoops(2, LoopType.Yoyo).SetUpdate(true);
                    callback?.Invoke();
                }
                catch (Exception e)
                {
                    Debug.LogException(e);
                }
                _canInteractUI = true;
            }
            return _canInteractUI;
        }
        public static bool SingleInteractUIWithDelay(UnityAction callback, float delayEnableInteract = 0.5f, bool playEffect = true)
        {
            if (_canInteractUI)
            {
                _canInteractUI = false;
                DOVirtual.DelayedCall(delayEnableInteract, () =>
                {
                    _canInteractUI = true;
                });
                if (playEffect)
                    PlayButtonSFXAndHaptic();

                try
                {
                    callback?.Invoke();
                }
                catch (Exception e)
                {
                    Debug.LogException(e);
                }
                return true;
            }
            return _canInteractUI;
        }
        public static bool SingleInteractUIWithDelay(Transform buttonScale, UnityAction callback, float delayEnableInteract = 0.5f, bool playEffect = true)
        {
            if (_canInteractUI)
            {
                _canInteractUI = false;
                DOVirtual.DelayedCall(delayEnableInteract, () =>
                {
                    _canInteractUI = true;
                });
                if (playEffect)
                    PlayButtonSFXAndHaptic();

                try
                {
                    buttonScale.DOKill();
                    buttonScale.localScale = Vector3.one;
                    buttonScale.DOScale(1.2f, 0.15f).SetLoops(2, LoopType.Yoyo).SetUpdate(true);
                    callback?.Invoke();
                }
                catch (Exception e)
                {
                    Debug.LogException(e);
                }
                return true;
            }
            return _canInteractUI;
        }
        public static void PlayButtonSFXAndHaptic()
        {
            Sound.SoundManager.instance.PlayAudioOnce(Sound.SFXEnum.ButtonOnclick);
            //HapticManager.PlayHaptic();
        }
    }
}
