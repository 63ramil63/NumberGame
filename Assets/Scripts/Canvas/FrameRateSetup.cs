using UnityEngine;

public static class FrameRateSetup
{
    private static readonly int BaseFrameRate = 24;
    private static readonly int FastFrameRate = 60;

    // Запустится автоматически при старте игры без создания объектов на сцене
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void Init()
    {
        QualitySettings.vSyncCount = 0;
        SetBaseFrameRate();
    }

    public static void SetFastFrameRate()
    {
        Application.targetFrameRate = FastFrameRate;
    }

    public static void SetBaseFrameRate()
    {
        Application.targetFrameRate = BaseFrameRate;
    }
}
