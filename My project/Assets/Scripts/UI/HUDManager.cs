using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class HUDManager : MonoBehaviour
{
    [Header("Textes du HUD")]
    [SerializeField] TMP_Text _lapText;
    [SerializeField] TMP_Text _timerText;
    [SerializeField] TMP_Text _lapTimesText;
    [SerializeField] TMP_Text _malusText;
    [SerializeField] TMP_Text _bannerText;

    [Header("Références")]
    [SerializeField] ScreenMalusManager _malusManager;

    [Header("Réglages")]
    [SerializeField] int _hallucinationStartLap = 2;
    [SerializeField] float _bannerDuration = 3f;
    [SerializeField] bool _showIndividualLapTime = false;
    [SerializeField] int _maxDisplayedSplits = 6;

    readonly List<string> _lapSplits = new();

    float _elapsedTime;
    float _lastLapTimestamp;
    float _bannerTimer;
    int _currentLap = 1;
    ScreenMalusManager.FilterType _currentFilter = ScreenMalusManager.FilterType.Normal;

    void Start()
    {
        if (GameManager.Instance != null)
        {
            _currentLap = GameManager.Instance.CurrentLap;
            GameManager.Instance.OnNewLapStarted += HandleNewLap;
        }

        if (_malusManager != null)
        {
            _currentFilter = _malusManager.CurrentFilter;
            _malusManager.OnFilterChanged += HandleFilterChanged;
        }

        if (_bannerText != null)
            _bannerText.gameObject.SetActive(false);

        if (_lapTimesText != null)
            _lapTimesText.text = string.Empty;

        RefreshLapText();
        RefreshMalusText();
        RefreshTimerText();
    }

    void OnDestroy()
    {
        if (GameManager.Instance != null)
            GameManager.Instance.OnNewLapStarted -= HandleNewLap;

        if (_malusManager != null)
            _malusManager.OnFilterChanged -= HandleFilterChanged;
    }

    void Update()
    {
        if (GameManager.Instance != null && GameManager.Instance.CurrentState != GameManager.GameState.Playing)
            return;

        _elapsedTime += Time.deltaTime;
        RefreshTimerText();

        if (_bannerTimer > 0f && _bannerText != null)
        {
            _bannerTimer -= Time.deltaTime;

            if (_bannerTimer <= 0f)
            {
                _bannerText.gameObject.SetActive(false);
            }
            else if (_bannerTimer < 0.8f)
            {
                Color c = _bannerText.color;
                c.a = _bannerTimer / 0.8f;
                _bannerText.color = c;
            }
        }
    }

    void HandleNewLap(int currentLap, int roundNumber)
    {
        int completedLap = currentLap - 1;
        float splitTime = _showIndividualLapTime ? (_elapsedTime - _lastLapTimestamp) : _elapsedTime;
        _lastLapTimestamp = _elapsedTime;

        _lapSplits.Add($"Tour {completedLap} : {FormatTime(splitTime)}");

        if (_lapSplits.Count > _maxDisplayedSplits)
            _lapSplits.RemoveAt(0);

        RefreshLapTimesText();

        _currentLap = currentLap;
        RefreshLapText();
        RefreshMalusText();

        string hallucinationsNote = _currentLap >= _hallucinationStartLap ? "Hallucinations actives" : "";
        ShowBanner($"TOUR {_currentLap} !\nIvresse accrue\n{hallucinationsNote}");
    }

    void HandleFilterChanged(ScreenMalusManager.FilterType newFilter)
    {
        _currentFilter = newFilter;
        RefreshMalusText();
    }

    void RefreshLapText()
    {
        if (_lapText != null)
            _lapText.text = $"Tour {_currentLap}";
    }

    void RefreshLapTimesText()
    {
        if (_lapTimesText != null)
            _lapTimesText.text = string.Join("\n", _lapSplits);
    }

    void RefreshMalusText()
    {
        if (_malusText == null)
            return;

        string filterLabel = GetFilterLabel(_currentFilter);
        string hallucinationStatus = _currentLap >= _hallucinationStartLap ? "Actives" : "Inactives";

        _malusText.text = $"Vision : {filterLabel}\nHallucinations : {hallucinationStatus}";
    }

    void RefreshTimerText()
    {
        if (_timerText != null)
            _timerText.text = FormatTime(_elapsedTime);
    }

    string FormatTime(float time)
    {
        int minutes = Mathf.FloorToInt(time / 60f);
        int seconds = Mathf.FloorToInt(time % 60f);
        int centiseconds = Mathf.FloorToInt((time * 100f) % 100f);

        return $"{minutes:00}:{seconds:00}:{centiseconds:00}";
    }

    void ShowBanner(string message)
    {
        if (_bannerText == null)
            return;

        _bannerText.text = message;
        Color c = _bannerText.color;
        c.a = 1f;
        _bannerText.color = c;

        _bannerText.gameObject.SetActive(true);
        _bannerTimer = _bannerDuration;
    }

    string GetFilterLabel(ScreenMalusManager.FilterType filter)
    {
        return filter switch
        {
            ScreenMalusManager.FilterType.NoirEtBlanc => "Noir & Blanc",
            ScreenMalusManager.FilterType.Sepia => "Sépia",
            ScreenMalusManager.FilterType.Sobel => "Sobel",
            _ => "Normale"
        };
    }
}