using System.Collections;
using UnityEngine;

public class Animaciones : MonoBehaviour
{
    public GameObject NaveArte;

    private Vector3 posicionInicial;
    private Coroutine corrutinaIdle;

    public void Start()
    {
        // Guardar la posición inicial del arte de la nave para que siga acompañando a player
        posicionInicial = NaveArte.transform.localPosition;

        // Animación Idle permanentemente
        corrutinaIdle = StartCoroutine(AnimacionIdle());
    }
     IEnumerator AnimacionIdle()
    {
        while (true)
        {
            // Sube 
            float tiempoanimado = 0;

            while (tiempoanimado < 1.5f)
            {
                tiempoanimado += Time.deltaTime;

                float porcentaje = tiempoanimado / 1.5f;

                    NaveArte.transform.localPosition = Vector3.Lerp(posicionInicial + new Vector3(0, -0.15f, 0), posicionInicial + new Vector3(0, 0.15f, 0),porcentaje);

                yield return null;
            }

            // Baja
            tiempoanimado = 0f;

            while (tiempoanimado < 1.5f)
            {
                tiempoanimado += Time.deltaTime;

                float porcentaje = tiempoanimado / 1.5f;

                NaveArte.transform.localPosition = Vector3.Lerp(posicionInicial + new Vector3(0, 0.15f, 0), posicionInicial + new Vector3(0, -0.15f, 0), porcentaje);

                yield return null;
            }
        }
    }

    public void Derecha()
    {
        Debug.LogWarning("Derecha");
        NaveArte.transform.localRotation = Quaternion.Euler(0, 90, 0);
    }
    public void Izquierda()
    {
        Debug.LogWarning("Izquierda");
        NaveArte.transform.localRotation = Quaternion.Euler(0, -90, 0);
    }
    public void Arriba()
    {
        Debug.LogWarning("Arriba");
        NaveArte.transform.localRotation = Quaternion.Euler(0, 0, 0);
    }
    public void Abajo()
    {
        Debug.LogWarning("Abajo");
        NaveArte.transform.localRotation = Quaternion.Euler(0, 180, 0);
    }
}