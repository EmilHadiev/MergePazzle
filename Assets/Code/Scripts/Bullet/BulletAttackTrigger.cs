using UnityEngine;

public class BulletAttackTrigger : MonoBehaviour
{
    [SerializeField] private TriggerObserver _observer;

    private IRobotData _data;
    private IRobot _owner;

    private void OnValidate()
    {
        _observer ??= GetComponent<TriggerObserver>();
    }

    private void OnEnable()
    {
        _observer.Entered += OnEntered;
    }

    private void OnDisable()
    {
        _observer.Entered -= OnEntered;
        _observer.UnLock();
    }

    public void SetDamage(IRobotData data, IRobot owner)
    {
        _data = data;
        _owner = owner;
    }

    private void OnEntered(Collider collider)
    {
        if (IsAlly(collider))
            return;

        if (collider.TryGetComponent(out IHealth health))
        {
            if (_data == null)
            {
                Debug.Log(_data is null);
                return;
            }    

            health.TakeDamage(_data.GetTotalDamage());            
        }

        if (collider.TryGetComponent(out IDamageImpactView impactView))
        {
            impactView.Play(collider.ClosestPoint(transform.position));
        }
    }

    private bool IsAlly(Collider collider)
    {
        if (_owner == null)
            return false;

        if (collider.TryGetComponent(out IRobot anotherRobot))
            return anotherRobot.Side == _owner.Side;

        return false;
    }
}