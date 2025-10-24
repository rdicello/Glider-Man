using TMPro;
using UnityEngine;

public class ScoreDisplay : MonoBehaviour
{
    [SerializeField] private TMP_Text scoreText; // assign in Inspector
    [SerializeField] private string prefix = "Score: ";

    private void Start()
    {
        if (scoreText == null)
            scoreText = GetComponent<TMP_Text>();
    }

    private void Update()
    {
        if (GameManager.Instance != null)
        {
            scoreText.text = prefix + GameManager.Instance.score;
        }

        // Optionally, hide the text if in main menu
        scoreText.enabled = GameManager.Instance.CurrentState == GameManager.State.Playing ||
                            GameManager.Instance.CurrentState == GameManager.State.Flying;
    }
}
