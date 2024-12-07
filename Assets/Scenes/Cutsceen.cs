using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Video;

public class VideoSceneManager : MonoBehaviour
{
    public VideoPlayer videoPlayer; // Przeci¹gnij Video Player tutaj w Inspektorze
    public string nextSceneName;   // Nazwa nastêpnej sceny

    void Start()
    {
        videoPlayer.loopPointReached += OnVideoEnd; // Wywo³anie, gdy wideo siê koñczy
    }

    void OnVideoEnd(VideoPlayer vp)
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1); // Za³aduj nastêpn¹ scenê
    }
}
