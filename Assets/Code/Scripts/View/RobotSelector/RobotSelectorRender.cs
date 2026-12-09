using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using TMPro;
using UnityEngine;

public class RobotSelectorRender : MonoBehaviour
{
    [SerializeField] private TMP_Text _health;
    [SerializeField] private TMP_Text _damage;
    [SerializeField] private TMP_Text _attackSpeed;
    [SerializeField] private TMP_Text _range;
    [SerializeField] private TMP_Text _melee;

    private void Start()
    {
        _range.gameObject.SetActive(false);
        _melee.gameObject.SetActive(false);
    }

    public void SetData(IRobotData data)
    {
        _health.text = data.GetTotalHealth().ToString();
        _damage.text = data.GetTotalDamage().ToString();
        _attackSpeed.text = GetTotalAttackSpeed(data.StartAttackSpeed);
        ShowAttackType(data.AttackType);
    }

    private string GetTotalAttackSpeed(float attackSpeed)
    {
        // StartAttackSpeed задаётся как интервал между атаками в секундах.
        // Для отображения переводим его в количество атак в секунду.
        if (attackSpeed <= 0f || float.IsNaN(attackSpeed) || float.IsInfinity(attackSpeed))
            return "-";

        float attacksPerSecond = 1f / attackSpeed;
        return attacksPerSecond.ToString("0.0", CultureInfo.InvariantCulture);
    }

    private void ShowAttackType(AttackType attackType)
    {
        switch (attackType)
        {
            case AttackType.Range:
                _range.gameObject.SetActive(true);
                break;
            case AttackType.Melee:
                _melee.gameObject.SetActive(true);
                break;
        }
    }
}