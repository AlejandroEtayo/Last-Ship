using System.Collections;
using UnityEngine;

public class AnimacionAsteroide : MonoBehaviour
{
    public GameObject AsteroideArte;
    //En este caso se guarda la rotacion inicial del asteroide
    private Quaternion posicionInicial;
    private Coroutine corrutinaIdle;


    public void Start()
    {
        // Guardar la posición inicial del asteroide para que siga acompañando al trigger
        posicionInicial = AsteroideArte.transform.localRotation;
        corrutinaIdle = StartCoroutine(AnimacionIdle());

    }
    IEnumerator AnimacionIdle()
    {
        while (true)
        {
            float tiempoanimado = 10f;
            float tiempoTerminado = 0f;

            //Aqui se hace la rotacion del asteroide de 0 a 90 grados y luego de 90 a 0 grados

            Quaternion rotacionInicial = posicionInicial;
            Quaternion GiroInicial = posicionInicial;

            Quaternion rotacionFinal = posicionInicial * Quaternion.Euler(0, 0, 160);
            
            //Quaternion GiroFinal = posicionInicial * Quaternion.Euler(0, 450, 0);

            while (tiempoTerminado < tiempoanimado)
            {
                tiempoTerminado += Time.deltaTime;
                //Se calcula el porcentaje de tiempo transcurrido para interpolar la rotación
                float porcentaje = tiempoTerminado / tiempoanimado;
                AsteroideArte.transform.localRotation = Quaternion.Lerp(rotacionInicial, rotacionFinal, porcentaje);
                //AsteroideArte.transform.localRotation = Quaternion.Lerp(GiroInicial, GiroFinal, porcentaje);
                yield return null;
            }
            while (tiempoTerminado > tiempoanimado)
            {
                tiempoTerminado -= Time.deltaTime;
                //Se calcula el porcentaje de tiempo transcurrido para interpolar la rotación
                float porcentaje = tiempoTerminado / tiempoanimado;
                AsteroideArte.transform.localRotation = Quaternion.Lerp(rotacionInicial, rotacionFinal, porcentaje);
                //AsteroideArte.transform.localRotation = Quaternion.Lerp(GiroInicial, GiroFinal, porcentaje);
                yield return null;
            }
        }
    }
}
