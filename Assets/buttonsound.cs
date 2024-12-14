using UnityEngine;

public class PlaySoundOnClick : MonoBehaviour
{
    public AudioSource nicniema; 

    public void PlaySound()
    {
        if (nicniema != null)
        {
            nicniema.Play();
        }
    }
}