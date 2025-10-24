using UnityEngine;
using UnityEngine.SceneManagement;

public class PauseUI : MonoBehaviour
{
    [SerializeField] private GameObject pausePanel; // The overlay panel

    private void Update()
    {


        pausePanel.SetActive(GameManager.Instance.isPaused());
    }

    // Button functions
    public void OnQuitButton()
    {

        SceneManager.LoadScene("Menu");
        GameManager.Instance.CurrentState = GameManager.State.MainMenu;
        GameManager.Instance.UpdateMusic();
    }

    public void OnResumeButton()
    {
        GameManager.Instance.ResumeGame();
    }
    private void Awake()
    {
        // Auto-assign itself if not set manually
        if (pausePanel == null)
            pausePanel = gameObject;
    }
}
