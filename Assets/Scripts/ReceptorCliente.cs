
using UnityEngine;

public class ReceptorCliente : MonoBehaviour
{
    [Header("Referencia al movimiento del cliente")]
    public ClienteRestaurante movimientoCliente;

    private bool tieneKebab = false;
    private bool tieneBebida = false;
    private bool pedidoEntregado = false;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Kebab") && !tieneKebab)
        {
            tieneKebab = true;
            Destroy(other.gameObject);
        }
        else if (other.CompareTag("Bebida") && !tieneBebida)
        {
            tieneBebida = true;
            Destroy(other.gameObject);
        }

        ComprobarEntrega();
    }

    private void ComprobarEntrega()
    {
        if (tieneKebab && tieneBebida && !pedidoEntregado)
        {
            pedidoEntregado = true;

            if (movimientoCliente != null)
            {
                movimientoCliente.EntregarOrden();
            }
            else
            {
                Debug.LogWarning(
                    "No se ha asignado ClienteRestaurante en ReceptorCliente."
                );
            }
        }
    }
}
