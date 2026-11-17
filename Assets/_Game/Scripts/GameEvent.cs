using UnityEngine;
using UnityEngine.Events;

public static class GameEvent
{
    public static UnityAction<object> PopupOpen;
    public static UnityAction<object> PopupClose;
}
