using UnityEngine;

public class DesvanecerSonido : MonoBehaviour
{
    public float duracion = 1.5f;   // lo que tarda en desvanecerse
    private AudioSource fuente;
    private float volumenInicial;
    private float tiempo = 0f;

    void Start()
    {
        fuente = GetComponent<AudioSource>();
        volumenInicial = fuente.volume;
    }

    void Update()
    {
        tiempo += Time.unscaledDeltaTime;
        fuente.volume = Mathf.Lerp(volumenInicial, 0f, tiempo / duracion);

        if (tiempo >= duracion)
            Destroy(gameObject);
    }
}