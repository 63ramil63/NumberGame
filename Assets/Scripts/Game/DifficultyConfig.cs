using System;
using UnityEngine;

[CreateAssetMenu(menuName = "Game/Difficulty Config", fileName = "DifficultyConfig")]
public class DifficultyConfig : ScriptableObject
{
    [Serializable]
    public struct DifficultyLevel
    {
        public string title;        // Easy, Normal, Hard
        public Vector2Int range;    // (0, 10), (0, 20), (10, 30)
    }

    public int[] numberCounts = { 3, 4, 5 };
    public DifficultyLevel[] difficulties =
    {
        new DifficultyLevel { title = "Easy", range = new Vector2Int(0, 10) },
        new DifficultyLevel { title = "Normal", range = new Vector2Int(0, 20) },
        new DifficultyLevel { title = "Hard", range = new Vector2Int(10, 30) }
    };

    private static DifficultyConfig cached;
    public static DifficultyConfig Instance
    {
        get
        {
            if (cached == null) cached = Resources.Load<DifficultyConfig>("DifficultyConfig");
            return cached;
        }
    }
}
