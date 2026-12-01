using UnityEngine;

[RequireComponent(typeof(DamageImpactView))]
[RequireComponent(typeof(RobotStability))]
public class DamageTrigger : MonoBehaviour
{
    private IHealth _health;
    private IRobotStability _stability;

    private void Awake()
    {
        _health = GetComponent<IHealth>();
        _stability = GetComponent<IRobotStability>();

        if (_stability == null)
            _stability = gameObject.AddComponent<RobotStability>();
    }

    private void OnEnable()
    {
        _health.DamageTaked += OnDamageTaked;
    }

    private void OnDisable()
    {
        _health.DamageTaked -= OnDamageTaked;
    }

    private void OnDamageTaked(float damage)
    {
        _stability.TryLostStability(damage);
    }
}