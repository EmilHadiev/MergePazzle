using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
[RequireComponent(typeof(TriggerObserver))]
[RequireComponent(typeof(BulletHider))]
[RequireComponent(typeof(BulletAttackTrigger))]
[RequireComponent(typeof(BulletMover))]
public class Bullet : MonoBehaviour
{
    [SerializeField] private BulletAttackTrigger _attacker;
    [SerializeField] private BulletHider _hider;
    [SerializeField] private ParticlePosition _particlePosition;

    public ParticlePosition ParticlePosition => _particlePosition;

    private void OnValidate()
    {
        _attacker ??= GetComponent<BulletAttackTrigger>();
        _hider ??= GetComponent<BulletHider>();
        _particlePosition ??= GetComponentInChildren<ParticlePosition>();
    }

    /// <summary>
    /// Robot data
    /// </summary>
    public void SetData(IRobotData robotData, IRobot owner)
    {
        _attacker.SetDamage(robotData, owner);
        _hider.SetOwner(owner);
    }
}
