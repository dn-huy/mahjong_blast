using UnityEngine;
using UnityEngine.UI;

public class PanelSetting : Base.UIPanelBase
{
    [SerializeField] Button _btClose;
    private void Start()
    {
        _btClose.onClick.AddListener(OnClickClose);
    }
    private void OnEnable()
    {
        GameEvent.PopupOpen?.Invoke(this);
    }
    protected override void OnDisable()
    {
        base.OnDisable();
        GameEvent.PopupClose?.Invoke(this);
    }
}
