using UnityEngine;

/// <summary>
/// Cierra el Canvas que le indiques. Se puede poner en el propio botón.
/// En el OnClick() del botón llama a CerrarPanel().
/// Si dejas el campo vacío, cierra el Canvas en el que está el botón.
/// </summary>
public class Cerrar : MonoBehaviour
{
    [Tooltip("El Canvas que se cierra al pulsar el botón. Vacío = el Canvas donde está este botón.")]
    [SerializeField] private GameObject canvasACerrar;

    /// <summary>Botón OK / último paso.</summary>
    public void CerrarPanel()
    {
        GameObject objetivo = canvasACerrar;

        // Si no se ha indicado, busca el Canvas principal que contiene este botón
        if (objetivo == null)
        {
            Canvas canvas = GetComponentInParent<Canvas>();
            if (canvas != null)
                objetivo = canvas.rootCanvas.gameObject;
        }

        if (objetivo != null)
            objetivo.SetActive(false);
    }
}