using UnityEngine;

public class AudioVideo : MonoBehaviour
{
    void Start()
    {
        GetComponent<AudioSource>().ignoreListenerPause = true;
    }
}
