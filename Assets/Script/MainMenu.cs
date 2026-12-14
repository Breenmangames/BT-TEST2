using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    public AudioManager audioManager; // Reference to the AudioManager script

    public void StartGame()
    {
        
        SceneManager.LoadScene("RemakeScene");


       /* if (AudioManager.Instance != null)
        {
            AudioManager.Instance.StopMusic();
        }*/
    }
    public void QuitGame()
    {
        
        Application.Quit();
    }
}
