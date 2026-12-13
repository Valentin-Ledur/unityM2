using UnityEngine;

public class fireBall : MonoBehaviour
{
    [SerializeField] float _speed = 8f;
    [SerializeField] float _timeBeforeExpiration = 1f;
    [SerializeField] float _knockbackForce = 12f;
    [SerializeField] bool _destroyOnHitPlayer = true;

    Vector3 _direction;

    void Awake()
    {
        _direction = transform.forward;
    }

    public void Init(Vector3 direction, float speed, float lifetime, float knockbackForce)
    {
        _direction = direction.normalized;
        _speed = speed;
        _timeBeforeExpiration = lifetime;
        _knockbackForce = knockbackForce;
    }

    void Start()
    {
        Destroy(gameObject, _timeBeforeExpiration);
    }

    void Update()
    {
        if (GameManager.Instance != null && GameManager.Instance.CurrentState != GameManager.GameState.Playing)
            return;

        transform.position += _direction * (_speed * Time.deltaTime);
    }

    void OnTriggerEnter(Collider other)
    {
        PlayerManager player = other.GetComponentInParent<PlayerManager>();
        if (player == null)
            return;

        player.ApplyKnockback(_direction * _knockbackForce);

        if (_destroyOnHitPlayer)
            Destroy(gameObject);
    }
}