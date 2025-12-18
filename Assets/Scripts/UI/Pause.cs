using UnityEngine;

public class Pause : MonoBehaviour
{
    public Canvas pauseinterface;

    public void PauseGame()
    {
        Time.timeScale = 0f;
        pauseinterface.gameObject.SetActive(true);
    }

    public void ResumeGame()
    {
        Time.timeScale = 1f;
        pauseinterface.gameObject.SetActive(false);
    }
}
