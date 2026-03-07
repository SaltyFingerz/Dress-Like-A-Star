using UnityEngine;

public class CountdownScript : MonoBehaviour
{//Applied to the ClockSetup object in the Treehouse scene.
    //Controls audio from clock.
    public AudioClip tickSound;
    public AudioClip tockSound;
    private AudioSource audioSource;

    private void Start()
    {
        audioSource = GetComponent<AudioSource>();
    }

    public void PlayTick()
    {
        if (tickSound != null && audioSource != null)
        {
            audioSource.PlayOneShot(tickSound);
        }
    }

    public void PlayTock()
    {
        if (tockSound != null && audioSource != null)
        {
            audioSource.PlayOneShot(tockSound);
        }
    }
}