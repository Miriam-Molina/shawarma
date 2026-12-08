using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Va en un objeto con un Collider (Is Trigger) + Rigidbody (Is Kinematic) en la salida.
/// Cuando el cliente entra (se ha ido), espera unos segundos y muestra el panel
/// delante del jugador con "Volver a jugar" o "Seguir". Antes de eso el panel está oculto.
/// </summary>
public class ReiniciarEscena : MonoBehaviour
{
    /// <summary>
    /// true si la escena se ha cargado por un reinicio (y no al empezar el juego).
    /// Lo usan otros scripts, p. ej. para no volver a enseñar la bienvenida.
    /// </summary>
    public static bool EsReinicio { get; private set; }

    // Cada vez que se le da a Play (o se abre el juego) empieza en false
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetearAlEmpezar()
    {
        EsReinicio = false;
    }

    [Header("Panel")]
    [Tooltip("El objeto del panel (Canvas) con los botones. Empieza oculto.")]
    [SerializeField] private GameObject panel;

    [Tooltip("Segundos de espera desde que termina la acción hasta que sale el panel.")]
    [SerializeField] private float espera = 4f;

    [Header("Colocación delante del jugador")]
    [Tooltip("Distancia del panel a la cabeza del jugador (en metros).")]
    [SerializeField] private float distancia = 1.3f;

    [Tooltip("Altura del panel respecto a los ojos (negativo = un poco más abajo).")]
    [SerializeField] private float alturaRespectoOjos = -0.1f;

    private bool accionTerminada;

    private void Start()
    {
        if (panel != null)
            panel.SetActive(false);
    }

    // El cliente empieza y termina en el mismo punto (puntoinicio),
    // así que primero tiene que SALIR de la zona y luego VOLVER a entrar.
    private bool clienteHaSalido;

    private void OnTriggerExit(Collider other)
    {
        if (other.GetComponentInParent<ClienteRestaurante>() != null)
            clienteHaSalido = true;
    }

    // El cliente vuelve a la salida = la acción ha terminado
    private void OnTriggerEnter(Collider other)
    {
        if (accionTerminada || !clienteHaSalido) return;
        if (other.GetComponentInParent<ClienteRestaurante>() == null) return;

        accionTerminada = true;
        StartCoroutine(MostrarPanelTrasEspera());
    }

    private IEnumerator MostrarPanelTrasEspera()
    {
        yield return new WaitForSeconds(espera);
        ColocarDelanteDelJugador();
        panel.SetActive(true);
    }

    private void ColocarDelanteDelJugador()
    {
        Camera cam = Camera.main;   // CenterEyeAnchor (tag MainCamera)
        if (cam == null || panel == null) return;

        Vector3 delante = cam.transform.forward;
        delante.y = 0f;
        delante.Normalize();

        Vector3 pos = cam.transform.position + delante * distancia;
        pos.y += alturaRespectoOjos;

        panel.transform.position = pos;
        // El Canvas mira hacia el jugador
        panel.transform.rotation = Quaternion.LookRotation(pos - cam.transform.position);
    }

    // ---------- Botones ----------

    /// <summary>Botón "Volver a jugar".</summary>
    public void VolverAJugar()
    {
        EsReinicio = true;   // la bienvenida ya no volverá a salir
        // Al recargar la escena, el jugador vuelve a la posición inicial del Camera Rig
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    /// <summary>Botón "Seguir": cierra el panel y se sigue como estaba.</summary>
    public void Seguir()
    {
        panel.SetActive(false);
        accionTerminada = false;   // si termina otra acción, puede volver a salir
        clienteHaSalido = false;
    }
}