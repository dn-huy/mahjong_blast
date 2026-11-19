using UnityEngine;
using UnityEngine.UI;

public abstract class ToggleSettingItem : MonoBehaviour
{
    [SerializeField] Button _button;
    protected bool _isOn;
    [SerializeField] GameObject _offImg;
    private void Awake()
    {
        _button.onClick.AddListener(OnClick);
        Init();
        UpdateUI();
    }
    protected abstract void Init();
    protected virtual void OnClick()
    {
        _isOn = !_isOn;
        OnValueChange();
        UpdateUI();
    }
    protected virtual void UpdateUI()
    {
        _offImg.SetActive(!_isOn);
    }
    protected abstract void OnValueChange();
}
