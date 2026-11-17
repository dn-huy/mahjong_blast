using System;
using UnityEngine;

namespace Base
{
    public abstract class BaseData<T> where T : class
    {
        protected string Key => GetType().Name;
        protected string FilePath => $"Custom_data_{Key}";
        protected abstract void Load();
        public void Save()
        {
            ES3.Save<T>(Key, this as T, FilePath);
        }
        protected T GetData()
        {
            if (!ES3.KeyExists(Key, FilePath))
            {
                throw new Exception($"Data {Key} not found!!!");
            }
            return ES3.Load<T>(Key, FilePath);
        }
        public virtual void TryLoadData()
        {
            try
            {
                Load();
            }
            catch (Exception e)
            {
                Debug.LogException(e);
                Save();
            }
        }
    }
}
