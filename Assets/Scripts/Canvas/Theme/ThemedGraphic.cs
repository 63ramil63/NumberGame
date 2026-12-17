using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Graphic))]
public class ThemedGraphic : MonoBehaviour
{
    [SerializeField] private ColorRole role = ColorRole.Text;
    private float a = 100f;

    private Graphic graphic;

    private void Awake()
    {
        graphic = GetComponent<Graphic>();
        a = graphic.color.a;
    }

    private void OnEnable()
    {
        SaveStorage.OnThemeChanged += Apply;
        Apply(SaveStorage.Theme);
    }

    private void OnDisable()
    {
        SaveStorage.OnThemeChanged -= Apply;
    }

    private void Apply(int theme)
    {
        Color color = ThemeColors.Get(theme, role);
        color.a = a;
        graphic.color = color;
    }
}
