using System.Collections;
using UnityEngine;

public class AnimacionAsteroide : MonoBehaviour
{
    public GameObject AsteroideArte;
    private Vector3 posicionInicial;
    private Coroutine corrutinaIdle;


    public void Start()
    {
        // Guardar la posición inicial del asteroide para que siga acompañando al trigger
        posicionInicial = AsteroideArte.transform.localRotation.eulerAngles;
        corrutinaIdle = StartCoroutine(AnimacionIdle());

    }
    IEnumerator AnimacionIdle()
    {
        while (true)
        {
            // Gira
            float tiempoanimado = 0;
            while (tiempoanimado < 1.5f)
            {
                tiempoanimado += Time.deltaTime;
                float porcentaje = tiempoanimado / 45f;
                AsteroideArte.transform.localRotation = Quaternion.Euler(Vector3.Lerp(posicionInicial + new Vector3(0, 0, 0), posicionInicial + new Vector3(0, 0, 45), porcentaje));
                yield return null;
            }
            // Gira
            tiempoanimado = 0f;
            while (tiempoanimado < 1.5f)
            {
                tiempoanimado += Time.deltaTime;
                float porcentaje = tiempoanimado / 45f;
                AsteroideArte.transform.localRotation = Quaternion.Euler(Vector3.Lerp(posicionInicial + new Vector3(0, 90, 45), posicionInicial + new Vector3(0, 0, 0), porcentaje));
                yield return null;
            }
        }
    }
}
