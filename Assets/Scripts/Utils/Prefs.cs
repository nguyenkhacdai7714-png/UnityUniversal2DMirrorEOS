using UnityEngine;

public static class Prefs
{
    private static string GetKey(PP key)
    {
        string instanceId = Application.isEditor 
            ? "Editor" 
            : new System.IO.DirectoryInfo(Application.dataPath).Parent.Name;

        return $"{instanceId}_{key}";
    }

    public static void SetString(PP key, string value)
    {
        PlayerPrefs.SetString(GetKey(key), value);
        PlayerPrefs.Save();
    }

    public static void SetInt(PP key, int value)
    {
        PlayerPrefs.SetInt(GetKey(key), value);
        PlayerPrefs.Save();
    }

    public static void SetFloat(PP key, float value)
    {
        PlayerPrefs.SetFloat(GetKey(key), value);
        PlayerPrefs.Save();
    }

    public static void SetBool(PP key, bool value)
    {
        PlayerPrefs.SetInt(GetKey(key), value ? 1 : 0);
        PlayerPrefs.Save();
    }

    public static string GetString(PP key, string defaultValue = "") => PlayerPrefs.GetString(GetKey(key), defaultValue);
    public static int GetInt(PP key, int defaultValue = 0) => PlayerPrefs.GetInt(GetKey(key), defaultValue);
    public static float GetFloat(PP key, float defaultValue = 0f) => PlayerPrefs.GetFloat(GetKey(key), defaultValue);
    public static bool GetBool(PP key, bool defaultValue = false) => PlayerPrefs.GetInt(GetKey(key), defaultValue ? 1 : 0) == 1;

    public static bool HasKey(PP key) => PlayerPrefs.HasKey(GetKey(key));

    public static void DeleteKey(PP key)
    {
        PlayerPrefs.DeleteKey(GetKey(key));
        PlayerPrefs.Save();
    }

    public static void DeleteAll()
    {
        PlayerPrefs.DeleteAll();
        PlayerPrefs.Save();
    }
}
