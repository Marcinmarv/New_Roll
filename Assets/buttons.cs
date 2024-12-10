using UnityEngine;
using UnityEngine.SceneManagement;

public class Buttons : MonoBehaviour
{
    public GameObject Menu;
    public GameObject OptionsPanel;
    public AudioSource sound;

    private void Start()
    {
        // Jeœli dŸwiêk jest przypisany w inspektorze, nie musisz go pobieraæ tutaj.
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
        if (sound != null) // SprawdŸ, czy AudioSource jest przypisany
        {
            sound.Play(); // Odtwórz dŸwiêk
        }

        // W³¹cz lub wy³¹cz panel opcji
        OptionsPanel.SetActive(isActive);
    }

    public void ExitGame()
    {
        Application.Quit();
    }
}
