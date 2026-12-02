using System.Collections;
using UnityEngine;

public class Animaciones : MonoBehaviour
{
    [SerializeField] private float velocidad = 3f;
    [SerializeField] private float derecha = 90f;
    [SerializeField] private float izquierda = -90f;
    [SerializeField] private float atras = 180f;
    [SerializeField] private float adelante = 0f;

    public Transform Nave;

    [SerializeField] private float altura = 0.15f;

    private Vector3 posicionInicial;

    private Quaternion rotacionInicial;
    public void Start()
    {
        posicionInicial = Nave.localPosition;
        rotacionInicial = Nave.localRotation;
        StartCoroutine(AnimacionIdle());
    }
     IEnumerator AnimacionIdle()
    {
        while (true)
        {
            Nave.localRotation = rotacionInicial;
            float tiempoanimado = 0f;

            while (tiempoanimado < 1)
            {
                tiempoanimado += Time.deltaTime * velocidad;
                Nave.position = Vector3.Lerp(posicionInicial, posicionInicial + Vector3.up * altura, tiempoanimado);
                yield return null;
            }

            tiempoanimado = 0f;

            while (tiempoanimado < 1)
            {
                tiempoanimado += Time.deltaTime * velocidad;
                Nave.position = Vector3.Lerp(posicionInicial + Vector3.up * altura, posicionInicial, tiempoanimado);
                yield return null;
            }
        }
    }

    public void GiroDerecha(float angulo)
    {
        Nave.rotation = Quaternion.Euler(0f, angulo, 0f);
    }
    public void GiroIzquierda(float angulo)
    {
        Nave.rotation = Quaternion.Euler(0f, angulo, 0f);
    }
    public void GiroAtras(float angulo)
    {
        Nave.rotation = Quaternion.Euler(0f, angulo, 0f);
    }
    public void GiroAdelante(float angulo)
    {
        Nave.rotation = Quaternion.Euler(0f, angulo, 0f);
    }
}