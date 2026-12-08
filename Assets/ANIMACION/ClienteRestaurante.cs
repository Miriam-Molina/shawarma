
using UnityEngine;
using System;

public class ClienteRestaurante : MonoBehaviour
{
    [Header("Puntos del recorrido en L")]
    public Transform puntoEsquina;
    public Transform puntoMostrador;
    public Transform puntoSalida;

    [Header("Ajustes de movimiento")]
    public float velocidad = 2.5f;
    public float velocidadGiro = 10f;
    public float distanciaParada = 0.1f;

    private Animator animator;

    [Header("Sonido al recibir el pedido")]
    public AudioSource sonidoEntrega;
    private enum EstadoCliente
    {
        YendoAEsquinaEntrada,
        YendoAlMostrador,
        EsperandoOrden,
        YendoAEsquinaSalida,
        YendoASalida
    }

    private EstadoCliente estadoActual = EstadoCliente.YendoAEsquinaEntrada;

    void Start()
    {
        animator = GetComponentInChildren<Animator>();

        if (animator == null)
        {
            Debug.LogError("No se ha encontrado el Animator del cliente.");
            return;
        }

        animator.SetBool("EstaCaminando", true);
    }

    void Update()
    {
        switch (estadoActual)
        {
            case EstadoCliente.YendoAEsquinaEntrada:
                MoverEnLineaRecta(puntoEsquina, () =>
                {
                    estadoActual = EstadoCliente.YendoAlMostrador;
                });
                break;

            case EstadoCliente.YendoAlMostrador:
                MoverEnLineaRecta(puntoMostrador, () =>
                {
                    estadoActual = EstadoCliente.EsperandoOrden;
                    animator.SetBool("EstaCaminando", false);
                });
                break;

            case EstadoCliente.EsperandoOrden:
                break;

            case EstadoCliente.YendoAEsquinaSalida:
                MoverEnLineaRecta(puntoEsquina, () =>
                {
                    estadoActual = EstadoCliente.YendoASalida;
                });
                break;

            case EstadoCliente.YendoASalida:
                MoverEnLineaRecta(puntoSalida, () =>
                {
                    Destroy(gameObject);
                });
                break;
        }
    }

    private void MoverEnLineaRecta(Transform destino, Action alLlegar)
    {
        if (destino == null) return;

        Vector3 destinoPlano = new Vector3(
            destino.position.x,
            transform.position.y,
            destino.position.z
        );

        Vector3 direccion = destinoPlano - transform.position;

        if (direccion.sqrMagnitude > 0.001f)
        {
            Quaternion rotacionObjetivo = Quaternion.LookRotation(direccion);

            transform.rotation = Quaternion.RotateTowards(
                transform.rotation,
                rotacionObjetivo,
                velocidadGiro * 50f * Time.deltaTime
            );

            // Se desplaza mientras gira, sin esperar a terminar la rotación.
            transform.position = Vector3.MoveTowards(
                transform.position,
                destinoPlano,
                velocidad * Time.deltaTime
            );
        }

        if (Vector3.Distance(transform.position, destinoPlano) <= distanciaParada)
        {
            transform.position = destinoPlano;
            alLlegar?.Invoke();
        }
    }

    public void EntregarOrden()
    {
        if (estadoActual == EstadoCliente.EsperandoOrden)
        {
            // Reproducir sonido al recibir el shawarma
            if (sonidoEntrega != null)
            {
                sonidoEntrega.Play();
            }

            // Activar caminar inmediatamente al recibir el pedido
            animator.SetBool("EstaCaminando", true);

            estadoActual = EstadoCliente.YendoAEsquinaSalida;

            Debug.Log("Pedido recibido: el cliente empieza a caminar.");
        }
    }
}
