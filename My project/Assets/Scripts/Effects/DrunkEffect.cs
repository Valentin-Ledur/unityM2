using Unity.Cinemachine;
using UnityEngine;

[RequireComponent(typeof(CinemachineCamera))]
public class DrunkCameraEffect : MonoBehaviour
{
    [Header("Intensité globale")]
    [Range(0f, 3f)]
    [SerializeField] float _drunkIntensity = 1f;

    [Header("Dérive diagonale de la visée (degrés / seconde)")]
    [SerializeField] float _swaySpeed = 1.1f;
    [SerializeField] float _horizontalDriftSpeed = 18f;
    [SerializeField] float _verticalDriftSpeed = 10f;
    [Tooltip("0 = diagonale stricte | 0.3 à 0.7 = houle de bateau plus fluide")]
    [Range(0f, 1.5f)]
    [SerializeField] float _wavePhaseOffset = 0.35f;

    [Header("Imprévisibilité (perte d'équilibre)")]
    [Tooltip("Ajoute des à-coups aléatoires pour que le joueur ne puisse pas mémoriser le rythme")]
    [SerializeField] float _randomDriftSpeed = 12f;
    [SerializeField] float _noiseSpeed = 0.6f;

    [Header("Roulis de l'horizon (Dutch)")]
    [SerializeField] float _rollAngle = 5f;

    CinemachineCamera _vcam;
    CinemachineOrbitalFollow _orbitalFollow;
    CinemachinePanTilt _panTilt;
    float _noiseSeedX;
    float _noiseSeedY;

    void Awake()
    {
        _vcam = GetComponent<CinemachineCamera>();
        _orbitalFollow = GetComponent<CinemachineOrbitalFollow>();
        _panTilt = GetComponent<CinemachinePanTilt>();

        _noiseSeedX = Random.Range(0f, 100f);
        _noiseSeedY = Random.Range(100f, 200f);
    }

    void Update()
    {
        if (Time.deltaTime <= 0f || _drunkIntensity <= 0f)
            return;

        float t = Time.time * _swaySpeed;

        float waveX = Mathf.Sin(t);
        float waveY = Mathf.Sin(t + _wavePhaseOffset);

        float noiseX = (Mathf.PerlinNoise(Time.time * _noiseSpeed, _noiseSeedX) * 2f) - 1f;
        float noiseY = (Mathf.PerlinNoise(Time.time * _noiseSpeed, _noiseSeedY) * 2f) - 1f;

        float deltaX = (waveX * _horizontalDriftSpeed + noiseX * _randomDriftSpeed) * _drunkIntensity * Time.deltaTime;
        float deltaY = (waveY * _verticalDriftSpeed + noiseY * _randomDriftSpeed * 0.5f) * _drunkIntensity * Time.deltaTime;

        if (_orbitalFollow != null)
        {
            _orbitalFollow.HorizontalAxis.Value = _orbitalFollow.HorizontalAxis.ClampValue(_orbitalFollow.HorizontalAxis.Value + deltaX);
            _orbitalFollow.VerticalAxis.Value = _orbitalFollow.VerticalAxis.ClampValue(_orbitalFollow.VerticalAxis.Value + deltaY);
        }
        else if (_panTilt != null)
        {
            _panTilt.PanAxis.Value = _panTilt.PanAxis.ClampValue(_panTilt.PanAxis.Value + deltaX);
            _panTilt.TiltAxis.Value = _panTilt.TiltAxis.ClampValue(_panTilt.TiltAxis.Value + deltaY);
        }

        LensSettings lens = _vcam.Lens;
        lens.Dutch = (waveX + noiseX * 0.35f) * _rollAngle * _drunkIntensity;
        _vcam.Lens = lens;
    }

    void OnDisable()
    {
        if (_vcam != null)
        {
            LensSettings lens = _vcam.Lens;
            lens.Dutch = 0f;
            _vcam.Lens = lens;
        }
    }

    public void SetDrunkIntensity(float intensity)
    {
        _drunkIntensity = Mathf.Clamp(intensity, 0f, 3f);
    }
}