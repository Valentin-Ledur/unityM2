using Unity.Cinemachine;
using UnityEngine;

public class MenuManager : MonoBehaviour
{
    [Header("Panneaux UI")]
    [SerializeField] GameObject _hudPanel;
    [SerializeField] GameObject _mainMenuPanel;
    [SerializeField] GameObject _pauseMenuPanel;

    [Header("Caméra")]
    [SerializeField] CinemachineInputAxisController _cameraInputController;

    void Start()
    {
        if (GameManager.Instance != null)
        {
            GameManager.Instance.OnStateChanged += HandleStateChanged;
            HandleStateChanged(GameManager.Instance.CurrentState);
        }
    }

    void OnDestroy()
    {
        if (GameManager.Instance != null)
            GameManager.Instance.OnStateChanged -= HandleStateChanged;
    }

    void HandleStateChanged(GameManager.GameState state)
    {
        bool isMainMenu = state == GameManager.GameState.MainMenu;
        bool isPlaying = state == GameManager.GameState.Playing;
        bool isPaused = state == GameManager.GameState.Paused;

        if (_mainMenuPanel != null) _mainMenuPanel.SetActive(isMainMenu);
        if (_pauseMenuPanel != null) _pauseMenuPanel.SetActive(isPaused);
        if (_hudPanel != null) _hudPanel.SetActive(isPlaying || isPaused);

        if (_cameraInputController != null)
            _cameraInputController.enabled = isPlaying;
    }

    public void OnPlayClicked() => GameManager.Instance?.StartGame();
    public void OnResumeClicked() => GameManager.Instance?.TogglePause();
    public void OnRestartClicked() => GameManager.Instance?.RestartGame();
    public void OnMainMenuClicked() => GameManager.Instance?.ReturnToMainMenu();
    public void OnQuitClicked() => GameManager.Instance?.QuitGame();
}