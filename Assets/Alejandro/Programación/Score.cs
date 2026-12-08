using UnityEngine;
using TMPro; // Para TextMesh Pro
public class Score : MonoBehaviour
{
    public int MaxScore;
    public int PosActual;
    public int record = 0; // Variable para almacenar el récord
    public TextMeshProUGUI PuntuacionTexto;
    public TextMeshProUGUI RecordTexto;     

    // Referencia al script de movimiento
    public Movimiento jugador;

    void Start()
    {
        record = PlayerPrefs.GetInt("HighScore", 0); // Cargar el récord guardado
        RecordTexto.text = "Récord: " + record; // Mostrar el récord en la interfaz
    }

    void Update()
    {
        // Obtener la posición actual del jugador desde el script de movimiento
        PosActual = (int)jugador.transform.position.z   ;

        // Actualizar el récord si se supera
        if (PosActual > MaxScore)
        {
            MaxScore = PosActual;
        }

        // Mostrar el récord en la interfaz
        PuntuacionTexto.text = MaxScore.ToString();
    }

    public void EvaluarPuntos(int puntos)
    {
        Debug.LogWarning("Puntos recibidos: " + puntos);
        Debug.LogWarning("Récord anterior: " + record);

        if (puntos > record)
        {
            record = puntos;
            PlayerPrefs.SetInt("HighScore", record);
            PlayerPrefs.Save();
            RecordTexto.text = "Récord: " + record.ToString(); // Actualizar el texto del récord
            Debug.LogWarning("¡Nuevo récord: " + record);

        }
        else
        {
            Debug.Log("Te quedaste corto.");
        }
    }
}



