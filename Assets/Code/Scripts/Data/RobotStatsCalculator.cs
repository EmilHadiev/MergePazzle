using System;

public class RobotStatsCalculator
{
    private const float HalfCoefficient = 0.5f;
    private const float UpgradePriceCoefficent = 0.85f;

    private readonly IRobotData _data;

    public RobotStatsCalculator(IRobotData data)
    {
        _data = data;
    }

    public float GetHealth() => GetValue(_data.StartHealth);

    public float GetDamage() => GetValue(_data.StartDamage);

    public int GetSellingPrice() => Convert.ToInt32(GetValue(_data.StartPrice, 1));

    public float GetTotalPrice() => GetValue(_data.StartPrice, UpgradePriceCoefficent);

    public float GetTotalStability() => _data.StartPoise * _data.RobotLevel;

    private float GetValue(float stat, float coefficent = HalfCoefficient) => stat * coefficent * _data.RobotLevel;
}