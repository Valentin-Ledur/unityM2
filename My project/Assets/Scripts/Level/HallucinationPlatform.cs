using UnityEngine;

public class HallucinationPlatform : MonoBehaviour
{
    public enum ParityCondition
    {
        Pair,
        Impair
    }

    [Header("Condition d'hallucination")]
    [Tooltip("La plateforme devient intangible si le nombre de la manche correspond à cette parité")]
    [SerializeField] ParityCondition _intangibleWhen = ParityCondition.Pair;

    [Tooltip("Tour à partir duquel cette plateforme peut devenir une hallucination (ex: 2 pour laisser le tour 1 normal)")]
    [SerializeField] int _minLapToActivate = 2;

    [Header("Indice visuel optionnel")]
    [Tooltip("Fait très légèrement vibrer/flotter la plateforme quand elle est fausse (décoche pour un piège pur)")]
    [SerializeField] bool _enableSubtleHint = true;
    [SerializeField] float _wobbleSpeed = 6f;
    [SerializeField] float _wobbleAmplitude = 0.03f;

    Collider[] _colliders;
    Vector3 _initialPosition;
    bool _isIntangible;

    void Awake()
    {
        _colliders = GetComponentsInChildren<Collider>(true);
        _initialPosition = transform.position;
    }

    void Start()
    {
        if (GameManager.Instance != null)
        {
            GameManager.Instance.OnNewLapStarted += UpdatePlatformState;
            UpdatePlatformState(GameManager.Instance.CurrentLap, GameManager.Instance.CurrentRoundNumber);
        }
    }

    void OnDestroy()
    {
        if (GameManager.Instance != null)
            GameManager.Instance.OnNewLapStarted -= UpdatePlatformState;
    }

    void Update()
    {
        if (!_isIntangible || !_enableSubtleHint)
            return;

        float offsetY = Mathf.Sin(Time.time * _wobbleSpeed + _initialPosition.x) * _wobbleAmplitude;
        transform.position = _initialPosition + new Vector3(0f, offsetY, 0f);
    }

    void UpdatePlatformState(int currentLap, int roundNumber)
    {
        if (currentLap < _minLapToActivate)
        {
            SetIntangible(false);
            return;
        }

        bool isEven = (roundNumber % 2) == 0;
        bool shouldBeIntangible = (_intangibleWhen == ParityCondition.Pair && isEven)
                               || (_intangibleWhen == ParityCondition.Impair && !isEven);

        SetIntangible(shouldBeIntangible);
    }

    void SetIntangible(bool intangible)
    {
        _isIntangible = intangible;

        foreach (Collider col in _colliders)
        {
            if (col != null)
                col.enabled = !intangible;
        }

        if (!intangible)
            transform.position = _initialPosition;
    }
}