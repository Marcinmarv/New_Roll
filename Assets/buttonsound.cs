using UnityEngine;

public class PlaySoundOnClick : MonoBehaviour
{
    public AudioSource nicniema; // èrÛd≥o düwiÍku

    public void PlaySound()
    {
        if (nicniema != null)
        {
            nicniema.Play();
        }
    }
}