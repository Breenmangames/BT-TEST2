using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    public AudioManager audioManager; // Reference to the AudioManager script

    public void StartGame()
    {
        // Load the game scene (replace "GameScene" with your actual scene name)
        SceneManager.LoadScene("RemakeScene");


        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.StopMusic();
        }
    }
    public void QuitGame()
    {
        // Quit the application
        Application.Quit();
    }
}
