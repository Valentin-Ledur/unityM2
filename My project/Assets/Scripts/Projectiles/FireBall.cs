using UnityEngine;

public class FireBall : MonoBehaviour
{
    public GameObject myPrefab;

    private float _baseY = 0;
    void Start()
    {
        Instantiate(myPrefab, new Vector3(0, 0, 0), Quaternion.identity);
    }

    void Update()
    {
        Instantiate(myPrefab, new Vector3(0, _baseY, 0), Quaternion.identity);

        _baseY += 0.0f;
    }
}
