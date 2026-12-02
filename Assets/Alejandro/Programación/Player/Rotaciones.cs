using UnityEngine;

public class Rotaciones : MonoBehaviour
{
    [SerializeField] private float Derecha = 90f;
    [SerializeField] private float Izquierda = -90f;
    [SerializeField] private float Atras = 180f;
    [SerializeField] private float Adelante = 0f;

    public Transform Nave;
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
