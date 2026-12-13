using UnityEngine;
using UnityEngine.InputSystem;
using System;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }
    public enum GameState { MainMenu, Playing, Paused, GameOver, Victory }

    public GameState CurrentState { get; private set; }
    public int CurrentLap { get; private set; } = 1;
    public int CurrentRoundNumber { get; private set; }

    // Tour en cours et plateforme concerné pour la disparition
    public event Action<int, int> OnNewLapStarted;
    public event Action<GameState> OnStateChanged;

    bool _startInMainMenu = true;

    InputAction _pauseAction;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject); // Reste entre chaque changement de scène
        CurrentRoundNumber = UnityEngine.Random.Range(1, 101);
        _pauseAction = InputSystem.actions.FindAction("Pause");
    }

    private void OnEnable()
    {
        if (_pauseAction != null)
        {
            _pauseAction.performed += OnPausePerformed;
            _pauseAction.Enable();
        }
    }

    void OnDisable()
    {
        if (_pauseAction != null)
        {
            _pauseAction.performed -= OnPausePerformed;
            _pauseAction.Disable();
        }
    }

    void Start()
    {
        ChangeState(_startInMainMenu ? GameState.MainMenu : GameState.Playing);
    }

    void OnPausePerformed(InputAction.CallbackContext ctx) => TogglePause();

    public void TogglePause()
    {
        if (CurrentState == GameState.Playing)
            ChangeState(GameState.Paused);
        else if (CurrentState == GameState.Paused)
            ChangeState(GameState.Playing);
    }

    public void ChangeState(GameState nextState)
    {
        CurrentState = nextState;

        bool isPlaying = CurrentState == GameState.Playing;
        Time.timeScale = isPlaying ? 1f : 0f;
        Cursor.lockState = isPlaying ? CursorLockMode.Locked : CursorLockMode.None;
        Cursor.visible = !isPlaying;

        OnStateChanged?.Invoke(CurrentState);
    }

    public void StartGame()
    {
        ChangeState(GameState.Playing);
    }

    public void CompleteLap()
    {
        CurrentLap++;
        CurrentRoundNumber = UnityEngine.Random.Range(1, 101); // Entre 1 et 100 (pair ou impair)

        Debug.Log($"Tour {CurrentLap} Nombre aléatoire : {CurrentRoundNumber}");
        OnNewLapStarted?.Invoke(CurrentLap, CurrentRoundNumber);
    }

    public void RestartGame()
    {
        CurrentLap = 1;
        CurrentRoundNumber = UnityEngine.Random.Range(1, 101);
        ChangeState(GameState.Playing);
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void ReturnToMainMenu()
    {
        CurrentLap = 1;
        CurrentRoundNumber = UnityEngine.Random.Range(1, 101);
        ChangeState(GameState.MainMenu);
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void QuitGame()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}
