using UnityEngine;
using TMPro;

/// <summary>
/// Botón del Canvas para alternar entre modo MANDOS y modo MANOS.
/// Siempre empieza con mandos. Va en el propio botón: en su OnClick() llama a Alternar().
/// </summary>
public class CambiarMandosManos : MonoBehaviour
{
    [Header("Mandos")]
    [SerializeField] private GameObject controllerRayInteractorIzquierdo;
    [SerializeField] private GameObject controllerRayInteractorDerecho;
    [SerializeField] private GameObject controllerVisualIzquierdo;
    [SerializeField] private GameObject controllerVisualDerecho;

    [Header("Manos")]
    [SerializeField] private GameObject handRayInteractorIzquierdo;
    [SerializeField] private GameObject handRayInteractorDerecho;
    [SerializeField] private GameObject handVisualIzquierda;
    [SerializeField] private GameObject handVisualDerecha;

    [Header("Botón")]
    [Tooltip("Texto del botón: 'Cambiar a manos' / 'Cambiar a mandos'.")]
    [SerializeField] private TMP_Text textoBoton;

    private bool usandoManos;

    private void Start()
    {
        // Siempre empieza con mandos
        AplicarModo(false);
    }

    /// <summary>Llamar desde el OnClick() del botón.</summary>
    public void Alternar()
    {
        AplicarModo(!usandoManos);
    }

    private void AplicarModo(bool manos)
    {
        usandoManos = manos;

        // Mandos: activos si NO estamos en modo manos
        Activar(controllerRayInteractorIzquierdo, !manos);
        Activar(controllerRayInteractorDerecho, !manos);
        Activar(controllerVisualIzquierdo, !manos);
        Activar(controllerVisualDerecho, !manos);

        // Manos: activas si estamos en modo manos
        Activar(handRayInteractorIzquierdo, manos);
        Activar(handRayInteractorDerecho, manos);
        Activar(handVisualIzquierda, manos);
        Activar(handVisualDerecha, manos);

        if (textoBoton != null)
            textoBoton.text = manos ? "Cambiar a mandos" : "Cambiar a manos";
    }

    private void Activar(GameObject obj, bool activo)
    {
        if (obj != null)
            obj.SetActive(activo);
    }
}