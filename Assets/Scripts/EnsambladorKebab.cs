using UnityEngine;

public class EnsambladorKebab : MonoBehaviour
{
    [Header("Prefab del Kebab")]
    [Tooltip("Arrastra aquí el Prefab del Kebab desde tu carpeta de Assets")]
    public GameObject kebabPrefab;

    [Header("Sonido de entrega")]
    public AudioSource sonidoEntrega;

    // Referencias a las instancias concretas de ingredientes sobre ESTE pan
    private GameObject carneDetectada;
    private GameObject tomateDetectado;
    private GameObject lechugaDetectada;

    private void OnTriggerEnter(Collider other)
    {
        // Detectar e identificar la copia específica de cada ingrediente
        if (other.CompareTag("Carne") && carneDetectada == null)
        {
            carneDetectada = other.gameObject;
        }
        else if (other.CompareTag("Tomate") && tomateDetectado == null)
        {
            tomateDetectado = other.gameObject;
        }
        else if (other.CompareTag("Lechuga") && lechugaDetectada == null)
        {
            lechugaDetectada = other.gameObject;
        }

        ComprobarEnsamblaje();
    }

    private void OnTriggerExit(Collider other)
    {
        // Si el jugador saca un ingrediente del pan antes de terminar, se libera el hueco
        if (other.gameObject == carneDetectada) carneDetectada = null;
        if (other.gameObject == tomateDetectado) tomateDetectado = null;
        if (other.gameObject == lechugaDetectada) lechugaDetectada = null;
    }

    private void ComprobarEnsamblaje()
    {
        // Cuando este pan tiene las 3 copias de ingrediente
        if (carneDetectada != null && tomateDetectado != null && lechugaDetectada != null)
        {

            Vector3 posicionPan = transform.position;
            Quaternion rotacionPan = transform.rotation;

            // 1. Destruir de la escena las copias exactas de ingredientes usadas
            Destroy(carneDetectada);
            Destroy(tomateDetectado);
            Destroy(lechugaDetectada);

            // 2. Generar una nueva copia del Kebab listo en esa misma posición
            if (kebabPrefab != null)
            {
                Instantiate(kebabPrefab, posicionPan, rotacionPan);
            }


            // 3. Destruir esta copia de pan para reemplazarla por el Kebab
            Destroy(gameObject);
        }
    }
}