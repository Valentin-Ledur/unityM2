using UnityEngine;

[RequireComponent(typeof(Collider))]
public class FinishLine : MonoBehaviour
{
    [Header("Destination")]
    [SerializeField] Transform _spawnPoint;

    [Header("Securite anti double declenchement")]
    [SerializeField] float _cooldown = 1f;

    float _lastTriggerTime = -10f;

    void OnTriggerEnter(Collider other)
    {
        if (Time.time - _lastTriggerTime < _cooldown)
            return;

        PlayerManager player = other.GetComponentInParent<PlayerManager>();
        if (player == null)
            return;

        _lastTriggerTime = Time.time;

        player.TeleportTo(_spawnPoint);

        if (GameManager.Instance != null)
            GameManager.Instance.CompleteLap();
    }
}