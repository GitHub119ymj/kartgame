using UnityEngine;
using UnityEngine.SceneManagement;

public enum GameState
{
    Menu,
    Countdown,
    Racing,
    Paused,
    Finished
}

/// <summary>
/// Central game manager. Manages game state, scene loading, and data persistence.
/// Singleton pattern ensures a single authoritative game state.
/// </summary>
public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    public GameState CurrentState { get; private set; } = GameState.Countdown;

    public event System.Action<GameState> OnStateChanged;
    public event System.Action OnRaceStart;
    public event System.Action OnRaceFinish;
    public event System.Action OnPause;
    public event System.Action OnResume;

    private const string BestLapTimeKey = "BestLapTime";

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    private void Start()
    {
        SetState(GameState.Racing);
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (CurrentState == GameState.Racing)
                PauseRace();
            else if (CurrentState == GameState.Paused)
                ResumeRace();
        }
    }

    public void SetState(GameState newState)
    {
        if (CurrentState == newState) return;

        GameState previousState = CurrentState;
        CurrentState = newState;
        OnStateChanged?.Invoke(newState);

        switch (newState)
        {
            case GameState.Racing:
                Time.timeScale = 1f;
                if (previousState == GameState.Countdown || previousState == GameState.Paused)
                    OnRaceStart?.Invoke();
                break;
            case GameState.Paused:
                Time.timeScale = 0f;
                OnPause?.Invoke();
                break;
            case GameState.Finished:
                OnRaceFinish?.Invoke();
                break;
        }
    }

    public void PauseRace()
    {
        SetState(GameState.Paused);
    }

    public void ResumeRace()
    {
        SetState(GameState.Racing);
        OnResume?.Invoke();
    }

    public void FinishRace()
    {
        SetState(GameState.Finished);
    }

    public void RestartRace()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void LoadScene(string sceneName)
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(sceneName);
    }

    #region Data Persistence

    public void SaveBestLapTime(float time)
    {
        float currentBest = LoadBestLapTime();
        if (time < currentBest)
        {
            PlayerPrefs.SetFloat(BestLapTimeKey, time);
            PlayerPrefs.Save();
        }
    }

    public float LoadBestLapTime()
    {
        return PlayerPrefs.GetFloat(BestLapTimeKey, Mathf.Infinity);
    }

    #endregion
}
