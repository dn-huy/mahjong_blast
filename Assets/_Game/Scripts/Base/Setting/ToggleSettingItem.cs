using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace Base
{
    public class ToggleSettingItem : ToggleSoundHapticBase
    {
        [SerializeField] RectTransform _handle = default;
        [Tooltip("X is on, Y is off")]
        [SerializeField] private Vector2 _posScrollOnOff = default;
        [SerializeField] private Image _imgBG;
        [SerializeField] private Image _imgHandle;
        [Tooltip("0 is on, 1 is off")]
        [SerializeField] private Sprite[] _sprBGOnOffs;
        [Tooltip("0 is on, 1 is off")]
        [SerializeField] private Sprite[] _sprHandleOnOffs;
        [Tooltip("0 is on, 1 is off")]
        [SerializeField] GameObject[] _textOnOffs;
        [SerializeField] GameObject _offImg;
        protected override void UpdateUI(bool isAnimate = true)
        {
            //if (_isOn)
            //{
            //    _imgBG.sprite = _sprBGOnOffs[0];
            //    _imgHandle.sprite = _sprHandleOnOffs[0];
            //    if (isAnimate)
            //        _handle.DOAnchorPos3DX(_posScrollOnOff.x, 0.1f).SetUpdate(true);
            //    else
            //        _handle.anchoredPosition = new Vector2(_posScrollOnOff.x, 0);
            //}
            //else
            //{
            //    _imgBG.sprite = _sprBGOnOffs[1];
            //    _imgHandle.sprite = _sprHandleOnOffs[1];
            //    if (isAnimate)
            //        _handle.DOAnchorPos3DX(_posScrollOnOff.y, 0.1f).SetUpdate(true);
            //    else
            //        _handle.anchoredPosition = new Vector2(_posScrollOnOff.y, 0);
            //}
            //_textOnOffs[0].SetActive(_isOn);
            //_textOnOffs[1].SetActive(!_isOn);
            _offImg.SetActive(!_isOn);
        }
    }
}

