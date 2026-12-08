
using UnityEngine;
using Oculus.Interaction;

public class GestorSonidosObjetos : MonoBehaviour
{
    public AudioClip sonidoAlSoltar;

    private Grabbable[] objetos;
    private bool[] estabanAgarrados;

    void Start()
    {
        objetos = GetComponentsInChildren<Grabbable>(true);
        estabanAgarrados = new bool[objetos.Length];

        for (int i = 0; i < objetos.Length; i++)
        {
            AudioSource audio = objetos[i].GetComponent<AudioSource>();

            if (audio == null)
                audio = objetos[i].gameObject.AddComponent<AudioSource>();

            audio.playOnAwake = false;
            audio.spatialBlend = 1f;
            audio.clip = sonidoAlSoltar;
        }

        Debug.Log("Objetos preparados: " + objetos.Length);
    }

    void Update()
    {
        for (int i = 0; i < objetos.Length; i++)
        {

            if (objetos[i] == null)
                continue;


            bool agarrado = objetos[i].SelectingPointsCount > 0;

            if (estabanAgarrados[i] && !agarrado)
            {
                AudioSource audio = objetos[i].GetComponent<AudioSource>();

                if (audio != null && sonidoAlSoltar != null)
                    audio.PlayOneShot(sonidoAlSoltar);
            }

            estabanAgarrados[i] = agarrado;
        }
    }
}
