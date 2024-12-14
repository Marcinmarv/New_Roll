using UnityEngine;
using UnityEngine.SceneManagement;

public class Buttons : MonoBehaviour
{
    public GameObject Menu;
    public GameObject OptionsPanel;
    public AudioSource sound;

    private void Start()
    {
        if (sound == null)
        {
            sound = GetComponent<AudioSource>();
        }
    }

    public void StartGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
    }

    public void Option(bool isActive)
    {
        if (sound != null) 
        {
            sound.Play();
        }
        OptionsPanel.SetActive(isActive);
    }

    public void ExitGame()
    {
        Application.Quit();
    }
}
