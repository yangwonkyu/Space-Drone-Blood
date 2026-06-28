using UnityEngine;
using UnityEngine.SceneManagement;

public class GameOverUI : MonoBehaviour
{
    public void OnRetry()
    {
        SceneManager.LoadScene("Main");
    }
    public void OnExit() 
    {
        Application.Quit();
    }
}