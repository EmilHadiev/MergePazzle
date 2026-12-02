using Cysharp.Threading.Tasks;
using System;
using System.Threading;
using UnityEngine;

public class BulletHider : MonoBehaviour
{
    [SerializeField] private TriggerObserver _observer;
    [SerializeField] private int _lifeTime = 5;

    private CancellationTokenSource _cts;
    private IRobot _owner;

    private void OnValidate()
    {
        _observer ??= GetComponent<TriggerObserver>();
    }

    private void OnEnable()
    {
        _observer.Entered += OnEntered;

        HideWithDelay().Forget();
    }

    private void OnDisable()
    {
        _observer.Entered -= OnEntered;
    }

    private void OnDestroy()
    {
        _cts?.Cancel();
        _cts?.Dispose();
    }

    public void SetOwner(IRobot owner)
    {
        _owner = owner;
    }

    private void OnEntered(Collider collider)
    {
        if (IsAlly(collider))
            return;

        Hide();
    }

    private bool IsAlly(Collider collider)
    {
        if (_owner == null)
            return false;

        if (collider.TryGetComponent(out IRobot anotherRobot))
            return _owner.Side == anotherRobot.Side;

        return false;
    }

    private async UniTask HideWithDelay()
    {
        _cts?.Cancel();
        _cts = new CancellationTokenSource();

        await UniTask.Delay(TimeSpan.FromSeconds(_lifeTime), cancellationToken: _cts.Token);
        Hide();
    }

    private void Hide() => gameObject.SetActive(false);
}