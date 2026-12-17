using System;
using UnityEngine;

public static class SaveStorage
{
    private static readonly int[] levels = { 3, 4, 5 };

    public static string RecordKey(int count, Vector2Int level) => $"best_time_{count}_{level.x}_{level.y}";
    private const string ThemeKey = "theme";
    private const string ShowRecordsKey = "show_records";

    public static event Action<int> OnThemeChanged;
    public static event Action<int> OnShowRecordChanged;
    public static event Action OnResetRecordChanged;

    public static float GetBest(int countOfNumbers, Vector2Int level)
    {
        float time = PlayerPrefs.GetFloat(RecordKey(countOfNumbers, level), -1f);
        return time;
    }

    public static bool TrySetBest(int countOfNumbers, Vector2Int level, float time)
    {
        float best = PlayerPrefs.GetFloat(RecordKey(countOfNumbers, level), -1f);
        if (best >= 0f && time >= best) return false;

        PlayerPrefs.SetFloat(RecordKey(countOfNumbers, level), time);
        PlayerPrefs.Save();
        return true;
    }

    public static void ResetRecords()
    {
        var config = DifficultyConfig.Instance;
        if (config == null) return;

        foreach (int count in config.numberCounts)
        {
            foreach (var diff in config.difficulties)
            {
                PlayerPrefs.DeleteKey(RecordKey(count, diff.range));
            }
        }

        PlayerPrefs.Save();
        OnResetRecordChanged?.Invoke();
    }

    public static int Theme
    {
        get => PlayerPrefs.GetInt(ThemeKey, 0);
        set
        {
            // 0 or 1
            int number = value % 2;
            PlayerPrefs.SetInt(ThemeKey, value % 2);
            PlayerPrefs.Save();
            OnThemeChanged?.Invoke(value % 2);
        }
    }

    public static int ShowRecord
    {
        get
        {
            return PlayerPrefs.GetInt(ShowRecordsKey, 0);
        }
        set
        {
            PlayerPrefs.SetInt(ShowRecordsKey, value % 2);
            PlayerPrefs.Save();
            OnShowRecordChanged?.Invoke(value % 2);
        }
    }
}
