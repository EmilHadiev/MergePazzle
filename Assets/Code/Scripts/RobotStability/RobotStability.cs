using UnityEngine;

public class RobotStability : MonoBehaviour, IRobotStability
{
    private ICharacterAnimator _animator;
    private IRobotData _data;

    private void Start()
    {
        var robot = GetComponent<IRobot>();
        _data = robot.Data;
        _animator = robot.Animator;
    }

    public void TryLostStability(float damage)
    {

    }
}