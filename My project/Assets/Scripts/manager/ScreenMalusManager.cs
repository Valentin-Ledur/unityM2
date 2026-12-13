using UnityEngine;

public class ScreenMalusManager : MonoBehaviour
{

    public FilterType CurrentFilter { get; private set; } = FilterType.Normal;
    public event System.Action<FilterType> OnFilterChanged;

    public enum FilterType
    {
        Normal = 0,
        NoirEtBlanc = 1,
        Sepia = 2,
        Sobel = 3
    }

    static readonly int FilterModeId = Shader.PropertyToID("_FilterMode");

    [Header("Références")]
    [SerializeField] Material _filterMaterial;
    [SerializeField] DrunkCameraEffect _drunkCamera;

    [Header("Progression des malus par tour")]
    [Tooltip("Ordre des filtres appliqués au tour 1, tour 2, tour 3, tour 4...")]
    [SerializeField]
    FilterType[] _lapFilterOrder =
    {
        FilterType.Normal,
        FilterType.Sepia,
        FilterType.NoirEtBlanc,
        FilterType.Sobel
    };

    [Tooltip("Si coché, après avoir fait le tour de la liste, choisit un filtre au hasard")]
    [SerializeField] bool _randomAfterCycle = true;

    [Header("Escalade d'ivresse caméra")]
    [SerializeField] float _baseDrunkIntensity = 1f;
    [SerializeField] float _drunkIncreasePerLap = 0.35f;

    void Start()
    {
        ApplyFilter(FilterType.Normal);

        if (_drunkCamera != null)
            _drunkCamera.SetDrunkIntensity(_baseDrunkIntensity);

        if (GameManager.Instance != null)
            GameManager.Instance.OnNewLapStarted += HandleNewLap;
    }

    void OnDestroy()
    {
        if (GameManager.Instance != null)
            GameManager.Instance.OnNewLapStarted -= HandleNewLap;

        ApplyFilter(FilterType.Normal);
    }

    void HandleNewLap(int currentLap, int roundNumber)
    {
        if (_lapFilterOrder != null && _lapFilterOrder.Length > 0)
        {
            FilterType nextFilter;
            int index = currentLap - 1;

            if (index < _lapFilterOrder.Length)
            {
                nextFilter = _lapFilterOrder[index];
            }
            else if (_randomAfterCycle)
            {
                // tirage aleatoire du prochain malus
                nextFilter = (FilterType)Random.Range(1, 4);
            }
            else
            {
                nextFilter = _lapFilterOrder[index % _lapFilterOrder.Length];
            }

            ApplyFilter(nextFilter);
        }

        if (_drunkCamera != null)
        {
            float newIntensity = _baseDrunkIntensity + (currentLap - 1) * _drunkIncreasePerLap;
            _drunkCamera.SetDrunkIntensity(newIntensity);
        }
    }

    public void ApplyFilter(FilterType filter)
    {
        CurrentFilter = filter;

        if (_filterMaterial != null)
            _filterMaterial.SetFloat(FilterModeId, (int)filter);

        OnFilterChanged?.Invoke(filter);
    }

    [ContextMenu("Tester Sépia")] void TestSepia() => ApplyFilter(FilterType.Sepia);
    [ContextMenu("Tester Noir et Blanc")] void TestBW() => ApplyFilter(FilterType.NoirEtBlanc);
    [ContextMenu("Tester Sobel")] void TestSobel() => ApplyFilter(FilterType.Sobel);
    [ContextMenu("Tester Normal")] void TestNormal() => ApplyFilter(FilterType.Normal);
}