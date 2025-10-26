using System;
using UnityEngine;

public class PrefsSaver<T> : ISaver<T>
{
    public bool Save(string key, T objectToSave)
    {
        try {
            var json = JsonUtility.ToJson(objectToSave);
            PlayerPrefs.SetString(key, json);
            PlayerPrefs.Save();
            return true;
        }
        catch (Exception e) {
            return false;
        }
    }

    public T Load(string key)
    {
        try {
            var jsonString = PlayerPrefs.GetString(key);
            return JsonUtility.FromJson<T>(jsonString);
        }
        catch (Exception e) {
            return default(T);
        }
    }
}
