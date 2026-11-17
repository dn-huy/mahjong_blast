using UnityEngine;

public class TestCustomData : Base.CustomSaveData
{
    int _value1;
    public int Value1
    {
        get => _value1;
        set
        {
            _value1 = value;
            ES3.Save(nameof(_value1), value, FilePath);
        }
    }
    int _value2;
    public int Value2
    {
        get => _value2;
        set
        {
            _value2 = value;
            SaveValue<int>("value2", value);
        }
    }
    int _value3;
    public int value3
    {
        get => _value3;
        set => SaveValue<int>("value3", value, ref _value3);
    }
    public TestCustomData()
    {
        _value1 = ES3.Load(nameof(_value1), FilePath, 0);
        _value2 = LoadValue<int>("value2", 0);
        _value3 = LoadValue<int>("value3", 0);
    }
}
