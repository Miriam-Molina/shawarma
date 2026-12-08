using UnityEngine;

/// <summary>
/// Ponlo en el Canvas de bienvenida. Si la escena se ha cargado por un reinicio
/// ("Volver a jugar" o "Reiniciar"), el Canvas se oculta y no vuelve a salir.
/// La primera vez que se juega, se ve con normalidad.
/// </summary>
public class OcultarSiReinicio : MonoBehaviour
{
    private void Awake()
    {
        if (ReiniciarEscena.EsReinicio)
            gameObject.SetActive(false);
    }
}