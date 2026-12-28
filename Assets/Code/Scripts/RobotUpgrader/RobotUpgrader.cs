using System;
using UnityEngine;
using Zenject;

[RequireComponent(typeof(RobotSizer))]
public class RobotUpgrader : MonoBehaviour, IRobotUpgrader
{
    public event Action Upgraded;
    private IRobotData _data;
    private IRobot _robot;

    [Inject] private readonly ICoinsStorage _coinsStorage;
    [Inject] private readonly IAiBudget _aiBudget;

    private void Start()
    {
        _robot = GetComponent<IRobot>();
        _data = _robot.Data;
    }

    public void TryUpgrade()
    {
        if (_robot == null)
            _robot = GetComponent<IRobot>();

        if (_data == null)
            _data = _robot.Data;

        int price = Convert.ToInt32(_data.GetUpgradePrice());

        bool paid = _robot.Side == RobotSide.Left ? _coinsStorage.TrySpend(price) 
            : _aiBudget.TrySpend(price);

        if (paid == false)
            return;
        LevelUp(price);
        Upgraded?.Invoke();
    }

    private void LevelUp(int paidPrice)
    {
        _data.LevelUp(paidPrice);
    }
}