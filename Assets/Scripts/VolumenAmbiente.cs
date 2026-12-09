using UnityEngine;
using UnityEngine.UI;
using TMPro;

/// <summary>
/// Va en el propio Slider. Controla el volumen de un sonido ambiental.
/// El 100 % del slider = el volumen que tenga puesto el AudioSource en su componente
/// (p. ej. si el AudioSource está en 0.129, 100 % = 0.129 y 50 % = 0.0645).
/// El 0 % es silencio.
/// </summary>
[RequireComponent(typeof(Slider))]
public class VolumenAmbiente : MonoBehaviour
{
    [Tooltip("Arrastra aquí el AudioSource del sonido ambiental. Su 'Volume' será el 100 % del slider.")]
    [SerializeField] private AudioSource sonidoAmbiente;

    [Tooltip("Porcentaje con el que empieza el slider (0 = silencio, 100 = el volumen del AudioSource).")]
    [Range(0, 100)]
    [SerializeField] private int volumenInicialPorcentaje = 50;

    [Tooltip("Texto (TextMeshPro) donde se muestra el porcentaje, p. ej. '50%'.")]
    [SerializeField] private TMP_Text textoPorcentaje;

    private Slider sliderVolumen;
    private float volumenMaximo = 1f;   // el volumen original del AudioSource = 100 %

    private void Start()
    {
        sliderVolumen = GetComponent<Slider>();

        // Guarda el volumen que tiene puesto el AudioSource: ese es el 100 %
        if (sonidoAmbiente != null)
            volumenMaximo = sonidoAmbiente.volume;

        float inicial = volumenInicialPorcentaje / 100f;

        sliderVolumen.minValue = 0f;   // 0 %
        sliderVolumen.maxValue = 1f;   // 100 %
        sliderVolumen.value = inicial;

        sliderVolumen.onValueChanged.AddListener(CambiarVolumen);
        CambiarVolumen(inicial);
    }

    private void CambiarVolumen(float valor)
    {
        if (sonidoAmbiente != null)
            sonidoAmbiente.volume = volumenMaximo * valor;

        MostrarPorcentaje(valor);
    }

    private void MostrarPorcentaje(float valor)
    {
        if (textoPorcentaje != null)
            textoPorcentaje.text = Mathf.RoundToInt(valor * 100f) + "%";
    }

    // En el editor: mueve el slider y el porcentaje al cambiar el valor inicial
    // (no toca el AudioSource, así su volumen sigue siendo tu 100 %)
    private void OnValidate()
    {
        float inicial = volumenInicialPorcentaje / 100f;

        Slider slider = GetComponent<Slider>();
        if (slider != null)
        {
            slider.minValue = 0f;
            slider.maxValue = 1f;
            slider.SetValueWithoutNotify(inicial);
        }

        MostrarPorcentaje(inicial);
    }
}