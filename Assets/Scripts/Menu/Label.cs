using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Label : MonoBehaviour
{
    [SerializeField] private int difficultyIndex; // 0 = Easy, 1 = Normal, 2 = Hard
    [SerializeField] private TMP_Text numberDifficult;
    [SerializeField] private TMP_Text wordDifficult;
    [SerializeField] private TMP_Text record;

    private DifficultyConfig.DifficultyLevel CurrentLevel =>
        DifficultyConfig.Instance.difficulties[difficultyIndex];

    private void OnEnable()
    {
        SaveStorage.OnResetRecordChanged += RefreshUI;
        GameInfo.OnCountChanged += RefreshUI;
        RefreshUI();
    }

    private void OnDisable()
    {
        SaveStorage.OnResetRecordChanged -= RefreshUI;
        GameInfo.OnCountChanged -= RefreshUI;
    }

    public void RefreshUI()
    {
        var level = CurrentLevel;
        numberDifficult.SetText($"{level.range.x} - {level.range.y}");
        wordDifficult.SetText(level.title);

        float best = SaveStorage.GetBest(GameInfo.CountOfNumbers, level.range);
        record.SetText(best < 0f ? "00:00" : best.ToString("F2"));
    }

    public void StartGame()
    {
        GameInfo.Range = CurrentLevel.range;
        // Загрузка игровой сцены
        SceneManager.LoadScene("GameScene");
    }
}