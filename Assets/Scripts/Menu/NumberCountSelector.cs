using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class NumberCountSelector : MonoBehaviour
{
    [Serializable]
    public class NumberTab
    {
        public int count;               // 3, 4 или 5
        public Button button;           // Кнопка (Number3, Number4, Number5)
        public Image background;        // Image с rounded_filled_128 на самой кнопке
        public TextMeshProUGUI label;   // Дочерний текст "3", "4" или "5"
    }

    [Header("Tabs")]
    [SerializeField] private NumberTab[] tabs;

    [Header("Theme Roles")]
    [SerializeField] private ColorRole activeBgRole = ColorRole.Text;         // Цвет активной плашки (белый в тёмной теме / чёрный в светлой)
    [SerializeField] private ColorRole activeTextRole = ColorRole.Background; // Цвет текста на активной плашке (инвертированный)
    [SerializeField] private ColorRole inactiveTextRole = ColorRole.Text;     // Цвет текста на неактивной вкладке

    public event Action<int> OnCountChanged;
    public int SelectedCount { get; private set; } = 3;

    private void Awake()
    {
        foreach (var tab in tabs)
        {
            int capturedCount = tab.count;
            tab.button.onClick.AddListener(() => Select(capturedCount));
        }
        SelectedCount = GameInfo.CountOfNumbers;
    }

    private void OnEnable()
    {
        SaveStorage.OnThemeChanged += UpdateVisuals;
        Select(SelectedCount);
    }

    private void OnDisable()
    {
        SaveStorage.OnThemeChanged -= UpdateVisuals;
    }

    public void Select(int count)
    {
        SelectedCount = count;
        // Если хранишь выбор в GameInfo, можно сразу обновлять его здесь:
        GameInfo.CountOfNumbers = count;

        UpdateVisuals(SaveStorage.Theme);
        OnCountChanged?.Invoke(count);
    }

    private void UpdateVisuals(int theme)
    {
        Color activeBg = ThemeColors.Get(theme, activeBgRole);
        Color activeText = ThemeColors.Get(theme, activeTextRole);
        Color inactiveText = ThemeColors.Get(theme, inactiveTextRole);

        foreach (var tab in tabs)
        {
            bool isSelected = tab.count == SelectedCount;

            Color bg = activeBg;
            bg.a = isSelected ? activeBg.a : 0f; // Не выключаем Image, а делаем прозрачным
            tab.background.color = bg;

            tab.label.color = isSelected ? activeText : inactiveText;
        }
    }
}
