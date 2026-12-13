using UnityEngine;

public class FireBallGenerator : MonoBehaviour
{
    [Header("Prefab")]
    public GameObject myPrefab;

    [Header("Rythme et position")]
    [SerializeField] float _timeInterval = 1.5f;
    [Tooltip("Décalage devant le cube pour éviter que la sphère naisse dedans")]
    [SerializeField] float _spawnOffset = 0.8f;

    [Header("Comportement de la sphère")]
    [SerializeField] float _fireballSpeed = 8f;
    [SerializeField] float _fireballLifetime = 1f;
    [SerializeField] float _knockbackForce = 12f;

    float _lastSpawnTime;

    void Start()
    {
        SpawnFireBall();
    }

    void Update()
    {
        if (GameManager.Instance != null && GameManager.Instance.CurrentState != GameManager.GameState.Playing)
            return;

        if (Time.time - _lastSpawnTime >= _timeInterval)
        {
            SpawnFireBall();
        }
    }

    void SpawnFireBall()
    {
        if (myPrefab == null)
            return;

        Vector3 spawnPos = transform.position + transform.forward * _spawnOffset;
        GameObject instance = Instantiate(myPrefab, spawnPos, transform.rotation);

        if (instance.TryGetComponent(out fireBall fb))
        {
            fb.Init(transform.forward, _fireballSpeed, _fireballLifetime, _knockbackForce);
        }

        _lastSpawnTime = Time.time;
    }

    void OnDrawGizmos()
    {
        Vector3 start = transform.position + transform.forward * _spawnOffset;
        Vector3 end = start + transform.forward * (_fireballSpeed * _fireballLifetime);

        Gizmos.color = Color.red;
        Gizmos.DrawLine(start, end);
        Gizmos.DrawWireSphere(end, 0.25f);
    }
}