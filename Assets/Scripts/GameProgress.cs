using UnityEngine;

/// <summary>
/// Stores the player's checkpoint and completion state across sessions.
/// Map indices are zero-based (0 = Room 1, 1 = Room 2, 2 = Room 3); 3 = End Room.
/// </summary>
public static class GameProgress
{
    private const string MapKey = "deepsignal.checkpoint.map";
    private const string CompletedKey = "deepsignal.checkpoint.completed";

    public const int FirstMap = 0;
    public const int LastMap = 2;
    public const int EndMap = 3;

    public static bool IsCompleted => PlayerPrefs.GetInt(CompletedKey, 0) == 1;

    public static int GetSavedMap()
    {
        if (IsCompleted) return EndMap;
        return Mathf.Clamp(PlayerPrefs.GetInt(MapKey, FirstMap), FirstMap, LastMap);
    }

    /// <summary>True when the player has advanced beyond the first room or finished the game.</summary>
    public static bool HasCheckpoint => IsCompleted || GetSavedMap() > FirstMap;

    /// <summary>Map index the gameplay scene should start from (0 for a fresh or finished run).</summary>
    public static int GetStartMap()
    {
        return IsCompleted ? FirstMap : GetSavedMap();
    }

    public static void SaveMap(int zeroBasedMap)
    {
        PlayerPrefs.SetInt(MapKey, Mathf.Clamp(zeroBasedMap, FirstMap, LastMap));
        PlayerPrefs.SetInt(CompletedKey, 0);
        PlayerPrefs.Save();
    }

    public static void SaveCompleted()
    {
        PlayerPrefs.SetInt(MapKey, EndMap);
        PlayerPrefs.SetInt(CompletedKey, 1);
        PlayerPrefs.Save();
    }

    public static void Clear()
    {
        PlayerPrefs.DeleteKey(MapKey);
        PlayerPrefs.DeleteKey(CompletedKey);
        PlayerPrefs.Save();
    }
}
