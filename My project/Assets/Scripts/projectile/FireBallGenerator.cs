using UnityEngine;

public class FireBallGenerator : MonoBehaviour
{
    public GameObject myPrefab;

    float _lastSpawnTime = 0f;
    float _timeInterval = 0.5f;

    private float _baseY = 0f;
    void Start()
    {
        Instantiate(myPrefab, new Vector3(0, 0, 0), Quaternion.identity);
    }

    void Update()
    {
        if (GameManager.Instance != null && GameManager.Instance.CurrentState != GameManager.GameState.Playing)
            return;

        if (Time.time - _lastSpawnTime >= _timeInterval)
        {
            Instantiate(myPrefab, new Vector3(0, _baseY, 0), Quaternion.identity);
            _lastSpawnTime = Time.time;

            _baseY += 0.0f;
        }
    }
}
