using UnityEngine;
using UnityEngine.SceneManagement;

public class PantallaGameOver : MonoBehaviour
{
    private bool muerto = false;

    void LateUpdate()
    {
        if (muerto) return;

        Vector3 posicionPantalla = Camera.main.WorldToViewportPoint(transform.position);

        if (posicionPantalla.x < -0.01f || posicionPantalla.x > 1.05f ||
            posicionPantalla.y < -0.01f || posicionPantalla.y > 1.05f)
        {
            Morir();
        }
    }

    public void Morir()
    {
        if (muerto) return;
        muerto = true;

        EfectosDeSonido.instance.SonarMotorEstropeado(transform.position);

        Time.timeScale = 0f;
        AudioListener.pause = true;
        SceneManager.LoadScene("Menu Muerte", LoadSceneMode.Additive);
    }
}