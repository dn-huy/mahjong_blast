using UnityEngine;

public class GameData : Base.CustomSaveData
{
    public int level
    {
        get => LoadValue("level", 1);
        set => SaveValue("level", value);
    }
}
