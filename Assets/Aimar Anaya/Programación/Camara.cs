using UnityEngine;

public class CamaraSeguimiento : MonoBehaviour
{
    public float velocidadAvance = 1.5f;
    public Transform jugador;
    public float suavizado = 5f;

    private float distanciaZ;
    private float zMinima;

    void Start()
    {
        zMinima = transform.position.z;

        if (jugador != null)
        {
            distanciaZ = transform.position.z - jugador.position.z;
        }
    }

    void LateUpdate()
    {
        // 1. La línea invisible avanza sola constantemente
        zMinima += velocidadAvance * Time.deltaTime;

        // 2. Calculamos dónde quiere estar la cámara respecto al jugador
        float zJugador = (jugador != null) ? jugador.position.z + distanciaZ : zMinima;

        // 3. SOLUCIÓN: Si tú avanzas mucho, arrastramos la línea contigo para que nunca se quede atrás
        if (zJugador > zMinima)
        {
            zMinima = zJugador;
        }

        // 4. Deslizamos la cámara suavemente hacia adelante sin parones
        Vector3 posicionFinal = new Vector3(transform.position.x, transform.position.y, zMinima);
        transform.position = Vector3.Lerp(transform.position, posicionFinal, suavizado * Time.deltaTime);
    }
}
