using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    public enum State
    {
        MainMenu,
        Playing,
        Flying,
        Paused,
        GameOver
    }

    public State CurrentState { get; set; } = State.MainMenu;

    [Header("Flying")]
    public bool canFly = false;

    [Header("Score")]
    public int score = 0;
    public float airTime = 0f;
    public float airTimeMultiplier = 1f;

    [Header("Pause")]
    [SerializeField] private KeyCode pauseButton = KeyCode.P;

    [Header("Music")]
    [SerializeField] private AudioClip menuMusic;
    [SerializeField] private AudioClip gameMusic;
    [SerializeField] private AudioSource musicSource;

    private void Awake()
    {
        canFly = false;
        if (Instance != null && Instance != this)
        {
            Destroy(this);
        }
        else
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
    }

    private void Update()
    {
        if (Input.GetKeyDown(pauseButton))
            TogglePause();

        // Increment airTime only while flying
        if (isFlying())
        {
            airTime += Time.deltaTime;
        }
    }

    public bool isPaused() => CurrentState == State.Paused;
    public bool isDead() => CurrentState == State.GameOver;
    public bool isFlying() => CurrentState == State.Flying;

    public void PauseGame()
    {
        CurrentState = State.Paused;
        Time.timeScale = 0f;
    }

    public void ResumeGame()
    {
        CurrentState = State.Playing;
        Time.timeScale = 1f;
    }

    public void TogglePause()
    {
        if (CurrentState == State.Paused)
            ResumeGame();
        else if (CurrentState == State.Playing)
            PauseGame();
    }

    public void ResetAirTime()
    {
        airTime = 0f;
    }

    public void AddScoreFromAirTime()
    {
        score += Mathf.RoundToInt(airTime * airTimeMultiplier);
        ResetAirTime();
    }

    public void UpdateMusic()
    {
        if (musicSource == null) return;

        switch (CurrentState)
        {
            case State.MainMenu:
                musicSource.clip = menuMusic;
                musicSource.loop = true;
                musicSource.Play();
                break;

            case State.Playing:
                musicSource.clip = gameMusic;
                musicSource.loop = true;
                musicSource.Play();
                break;

            case State.Paused:
            case State.GameOver:
                musicSource.Pause();
                break;
        }
    }
}
