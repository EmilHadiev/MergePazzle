using UnityEngine;

public interface IMover
{
    Transform Transform { get; }

    void SetTarget(Transform target);
    void StartMoving();
    void StopMoving();
}