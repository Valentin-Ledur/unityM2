using UnityEngine;

public class fireBall : MonoBehaviour
{
    static private float _timeBeforeExpiration = 1f;

    void Start()
    {
        Destroy(gameObject, _timeBeforeExpiration);
    }
}
