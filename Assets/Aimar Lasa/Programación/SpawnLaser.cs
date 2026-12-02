using UnityEngine;

public class SpawnLaser : MonoBehaviour
{
    public GameObject LaserGenerado;
    public Transform LugarSpawn;

    public float tiempoMinimo = 3f;
    public float tiempoMaximo = 10f;

    private float tiempoRestante;
    private GameObject laserAnterior;

    private void Start()
    {
        tiempoRestante = Random.Range(tiempoMinimo, tiempoMaximo);
    }

    private void Update()
    {
        tiempoRestante -= Time.deltaTime;

        if (tiempoRestante <= 0f && laserAnterior == null)
        {
            GenerarLaser();

            tiempoRestante = Random.Range(tiempoMinimo, tiempoMaximo);
        }
    }

    private void GenerarLaser()
    {
        if (LaserGenerado == null || LugarSpawn == null)
            return;

        laserAnterior = Instantiate(
            LaserGenerado,
            LugarSpawn.position,
            LugarSpawn.rotation
        );
    }
}
