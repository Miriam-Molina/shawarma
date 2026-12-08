using UnityEngine;
using UnityEngine.UI;
using TMPro;

/// <summary>
/// Va en el propio Slider. Controla el volumen de un sonido ambiental (0 = silencio, 1 = máximo)
/// y muestra el porcentaje en un texto.
/// </summary>
[RequireComponent(typeof(Slider))]
public class VolumenAmbiente : MonoBehaviour
{
    [Tooltip("Arrastra aquí el AudioSource del sonido ambiental.")]
    [SerializeField] private AudioSource sonidoAmbiente;

    [Tooltip("Intensidad inicial del sonido y posición inicial del slider (0 = silencio, 1 = máximo).")]
    [Range(0f, 1f)]
    [SerializeField] private float volumenInicial = 0.5f;

    [Tooltip("Texto (TextMeshPro) donde se muestra el porcentaje, p. ej. '50%'.")]
    [SerializeField] private TMP_Text textoPorcentaje;

    private Slider sliderVolumen;

    private void Start()
    {
        sliderVolumen = GetComponent<Slider>();

        sliderVolumen.minValue = 0f;   // silencio
        sliderVolumen.maxValue = 1f;   // máximo
        sliderVolumen.value = volumenInicial;

        sliderVolumen.onValueChanged.AddListener(CambiarVolumen);
        CambiarVolumen(volumenInicial);
    }

    private void CambiarVolumen(float valor)
    {
        if (sonidoAmbiente != null)
            sonidoAmbiente.volume = valor;

        MostrarPorcentaje(valor);
    }

    private void MostrarPorcentaje(float valor)
    {
        if (textoPorcentaje != null)
            textoPorcentaje.text = Mathf.RoundToInt(valor * 100f) + "%";
    }

    // Mueve el slider y el porcentaje en el editor al cambiar "Volumen Inicial"
    private void OnValidate()
    {
        Slider slider = GetComponent<Slider>();
        if (slider != null)
        {
            slider.minValue = 0f;
            slider.maxValue = 1f;
            slider.SetValueWithoutNotify(volumenInicial);
        }

        MostrarPorcentaje(volumenInicial);
    }
}