using UnityEngine;
using UnityEngine.UI;

public class SettingsButton : MonoBehaviour
{
    [SerializeField] private Button resetRecordButton;
    [SerializeField] private Button switchThemeButton;

    private void Awake()
    {
        switchThemeButton.onClick.AddListener(SwitchTheme);
        resetRecordButton.onClick.AddListener(ResetRecord);
    }

    private void OnDestroy()
    {
        switchThemeButton.onClick.RemoveListener(SwitchTheme);
        resetRecordButton.onClick.RemoveListener(ResetRecord);
    }
    private void SwitchTheme()
    {
        SaveStorage.Theme = (SaveStorage.Theme + 1) % 2;
    }
    private void ResetRecord()
    {
        SaveStorage.ResetRecords();
    }
}
