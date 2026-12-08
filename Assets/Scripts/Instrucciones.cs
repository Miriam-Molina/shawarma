using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Canvas de instrucciones paso a paso. Va en el propio Canvas de los pasos.
///  - Botón "Siguiente": en su OnClick() llama a Siguiente(...) y arrastra el panel que debe salir.
/// </summary>
public class Instrucciones : MonoBehaviour
{
    [Tooltip("El panel que se ve primero (Paso 1).")]
    [SerializeField] private GameObject panelSiguiente;

    private GameObject panelActual;

    private void Start()
    {
        // Oculta todos los paneles menos el primero
        // (los paneles son los hijos con Image; ISDK_RayCanvasInteraction no se toca)
        foreach (Transform hijo in transform)
        {
            if (hijo.GetComponent<Image>() != null)
                hijo.gameObject.SetActive(hijo.gameObject == panelSiguiente);
        }

        panelActual = panelSiguiente;
    }

    /// <summary>Botón "Siguiente": oculta el panel actual y muestra el que le pases.</summary>
    public void Siguiente(GameObject siguientePanel)
    {
        if (panelActual != null)
            panelActual.SetActive(false);

        if (siguientePanel != null)
            siguientePanel.SetActive(true);

        panelActual = siguientePanel;
    }
}