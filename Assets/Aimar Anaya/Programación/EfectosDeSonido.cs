using UnityEngine;
using UnityEngine.UI;

public class EfectosDeSonido : MonoBehaviour
{
    public static EfectosDeSonido instance;

    [Header("Sonidos")]
    public AudioClip laser;
    public AudioClip naveMovimiento;
    public AudioClip asteroide;
    public AudioClip motorEstropeado;

    public Slider slidersonido;
    void Awake()
    {
        instance = this;
    }

    public void SonarLaser(Vector3 posicion)
    {
        AudioSource.PlayClipAtPoint(laser, posicion);
    }

    public void SonarNaveMovimiento(Vector3 posicion)
    {
        AudioSource.PlayClipAtPoint(naveMovimiento, posicion, 0.45f);
    }

    public void SonarAsteroide(Vector3 posicion)
    {
        AudioSource.PlayClipAtPoint(asteroide, posicion);
    }

    public void SonarMotorEstropeado(Vector3 posicion)
    {
        GameObject objetoSonido = new GameObject("SonidoMuerte");
        AudioSource fuente = objetoSonido.AddComponent<AudioSource>();
        fuente.clip = motorEstropeado;
        fuente.volume = 0.2f;
        fuente.ignoreListenerPause = true;
        fuente.Play();

        objetoSonido.AddComponent<DesvanecerSonido>();
    }

    public void SonidosSlider()
    {
        AudioListener.volume = slidersonido.value;
    }

}
