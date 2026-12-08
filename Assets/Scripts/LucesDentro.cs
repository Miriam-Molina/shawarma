using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Rendering;

/// <summary>
/// Interruptor tipo switch para encender y apagar las luces del kebab.
/// Va en el propio Toggle.
/// ENCENDIDO: fondo verde, bolita gris clara a la derecha.
/// APAGADO:   fondo blanco, bolita gris oscura a la izquierda (X = -9.8).
/// </summary>
[RequireComponent(typeof(Toggle))]
public class LucesDentro : MonoBehaviour
{
    [Header("Estado inicial")]
    [Tooltip("¿Empieza encendido al darle a Play?")]
    [SerializeField] private bool encendidasAlEmpezar = true;

    [Header("Piezas del switch")]
    [Tooltip("La píldora del fondo (Background).")]
    [SerializeField] private Image fondo;

    [Tooltip("La bolita (Checkmark).")]
    [SerializeField] private Image bolita;

    [Header("Encendido (colores en hexadecimal)")]
    [SerializeField] private string colorFondoEncendido = "#1ACC1A";   // verde
    [SerializeField] private string colorBolitaEncendido = "#D3D3D3";  // gris claro
    [Tooltip("Posición X de la bolita cuando está encendido (pon la que tienes ahora).")]
    [SerializeField] private float posXEncendido = 9.8f;

    [Header("Apagado (colores en hexadecimal)")]
    [SerializeField] private string colorFondoApagado = "#FFFFFF";     // blanco
    [SerializeField] private string colorBolitaApagado = "#4A4A4A";    // gris oscuro
    [SerializeField] private float posXApagado = -9.8f;

    [Header("Luz ambiente (Window > Rendering > Lighting > Environment)")]
    [Tooltip("Environment Lighting > Intensity Multiplier con las luces ENCENDIDAS.")]
    [SerializeField] private float ambienteEncendido = 0.6f;
    [Tooltip("Environment Reflections > Intensity Multiplier con las luces ENCENDIDAS.")]
    [SerializeField] private float reflejosEncendido = 1f;
    [Tooltip("Environment Lighting > Intensity Multiplier con las luces APAGADAS.")]
    [SerializeField] private float ambienteApagado = 0f;
    [Tooltip("Environment Reflections > Intensity Multiplier con las luces APAGADAS.")]
    [SerializeField] private float reflejosApagado = 0.435f;

    [Header("Animación")]
    [Tooltip("Velocidad del deslizamiento (más alto = más rápido).")]
    [SerializeField] private float velocidad = 10f;

    private Toggle interruptor;
    private float progreso;   // 0 = apagado, 1 = encendido
    private float objetivo;

    // Luz ambiente tal y como estaba al darle a Play
    private SphericalHarmonicsL2 ambienteOriginal;
    private float intensidadOriginal = 1f;
    private float reflejosOriginal = 1f;
    private bool ambienteGuardado;

    private void Start()
    {
        GuardarAmbienteOriginal();

        interruptor = GetComponent<Toggle>();

        // Que el Toggle no esconda la bolita al apagarse
        interruptor.graphic = null;

        interruptor.isOn = encendidasAlEmpezar;
        interruptor.onValueChanged.AddListener(Alternar);

        progreso = objetivo = encendidasAlEmpezar ? 1f : 0f;
        Alternar(encendidasAlEmpezar);
        ActualizarVisual(progreso);
    }

    private void Update()
    {
        if (!Mathf.Approximately(progreso, objetivo))
        {
            progreso = Mathf.MoveTowards(progreso, objetivo, velocidad * Time.deltaTime);
            ActualizarVisual(progreso);
        }
    }

    /// <summary>Se llama solo al pulsar el switch.</summary>
    private void Alternar(bool encendidas)
    {
        objetivo = encendidas ? 1f : 0f;
    }

    private void ActualizarVisual(float t)
    {
        if (fondo != null)
            fondo.color = Color.Lerp(Hex(colorFondoApagado), Hex(colorFondoEncendido), t);

        if (bolita != null)
        {
            bolita.color = Color.Lerp(Hex(colorBolitaApagado), Hex(colorBolitaEncendido), t);

            Vector2 pos = bolita.rectTransform.anchoredPosition;
            pos.x = Mathf.Lerp(posXApagado, posXEncendido, t);
            bolita.rectTransform.anchoredPosition = pos;
        }

        // La luz ambiente solo se toca en Play, para no cambiar los ajustes de la escena en el editor
        if (Application.isPlaying && ambienteGuardado)
        {
            // No se recalcula la luz ambiente (eso la oscurecía de más):
            // se escala la que ya había al darle a Play.
            float ambiente = Mathf.Lerp(ambienteApagado, ambienteEncendido, t);
            RenderSettings.ambientProbe = ambienteOriginal * (ambiente / intensidadOriginal);
            RenderSettings.ambientIntensity = ambiente;

            RenderSettings.reflectionIntensity = Mathf.Lerp(reflejosApagado, reflejosEncendido, t);
        }
    }

    private void GuardarAmbienteOriginal()
    {
        ambienteOriginal = RenderSettings.ambientProbe;
        intensidadOriginal = RenderSettings.ambientIntensity > 0.001f
            ? RenderSettings.ambientIntensity
            : ambienteEncendido;
        reflejosOriginal = RenderSettings.reflectionIntensity;
        ambienteGuardado = true;
    }

    // Al salir, deja la luz ambiente como estaba
    private void OnDestroy()
    {
        if (!ambienteGuardado) return;
        RenderSettings.ambientProbe = ambienteOriginal;
        RenderSettings.ambientIntensity = intensidadOriginal;
        RenderSettings.reflectionIntensity = reflejosOriginal;
    }

    // Convierte "#RRGGBB" en Color. Si el texto está mal escrito, devuelve magenta para que se note.
    private static Color Hex(string hex)
    {
        if (!hex.StartsWith("#")) hex = "#" + hex;
        return ColorUtility.TryParseHtmlString(hex, out Color c) ? c : Color.magenta;
    }

    // Muestra en el editor cómo empezará el switch
    private void OnValidate()
    {
        Toggle t = GetComponent<Toggle>();
        if (t != null)
            t.SetIsOnWithoutNotify(encendidasAlEmpezar);

        ActualizarVisual(encendidasAlEmpezar ? 1f : 0f);
    }
}