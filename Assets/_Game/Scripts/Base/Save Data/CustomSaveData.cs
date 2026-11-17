using UnityEngine;

namespace Base
{
    public abstract class CustomSaveData
    {
        protected string FilePath => $"Custom_data_{GetType().Name}";
        protected void SaveValue<T>(string name, T value)
        {
            ES3.Save<T>(name, value, FilePath);
        }
        protected void SaveValue<T>(string name, T value, ref T valueRef)
        {
            valueRef = value;
            ES3.Save<T>(name, value, FilePath);
        }
        protected T LoadValue<T>(string name, T defaultValue)
        {
            return ES3.Load<T>(name, FilePath, defaultValue);
        }
    }
}
