using System;
using UnityEngine;

public class GameInfo
{
    private static int countOfNumbers = 3;
    public static int CountOfNumbers
    {
        get => countOfNumbers;
        set
        {
            if (countOfNumbers == value) return;
            countOfNumbers = value;
            OnCountChanged?.Invoke();
        }
    }

    public static event Action OnCountChanged;
    public static FirstRowButton selectedObj;
    public static Vector2Int Range = new Vector2Int(0, 10);
}
