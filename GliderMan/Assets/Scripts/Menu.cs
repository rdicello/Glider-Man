using UnityEngine;
using UnityEngine.SceneManagement;

public class Menu : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        GameManager.Instance.UpdateMusic();
    }

    // Update is called once per frame
    void Update()
    {

    }

    public void OnPlayButton()
    {
        SceneManager.LoadScene("Playing");
        GameManager.Instance.CurrentState = GameManager.State.Playing;
        GameManager.Instance.UpdateMusic();

    }

    public void OnQuitButton()
    {
        Application.Quit();
    }
}
