using System;
using System.Globalization;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Zenject;

public class RobotSelectorRender : MonoBehaviour
{
    [SerializeField] private TMP_Text _health;
    [SerializeField] private TMP_Text _damage;
    [SerializeField] private TMP_Text _range;
    [SerializeField] private TMP_Text _melee;
    [SerializeField] private TMP_Text _price;
    [SerializeField] private TMP_Text _name;
    [SerializeField] private Image _attackType;
    [SerializeField] private Sprite _rangeSprite;
    [SerializeField] private Sprite _meleeSprite;

    [Inject] private IEnvirData _data;

    private void Awake()
    {
        SetActive(_range, false);
        SetActive(_melee, false);
        SetActive(_attackType, false);
    }

    public void SetData(IRobotData data)
    {
        if (data == null)
        {
            Debug.LogError($"{nameof(RobotSelectorRender)}: data is null", this);
            return;
        }

        if (_health == null || _damage == null || _name == null)
        {
            Debug.LogError($"{nameof(RobotSelectorRender)}: text references are not assigned", this);
            return;
        }

        _health.text = Convert.ToInt32(data.GetTotalHealth()).ToString();
        _damage.text = GetDPS(data.GetTotalDamage(), data.StartAttackSpeed);
        _name.text = data.GetName(_data.Language);
        Debug.Log(_data.Language + " lang");
        //_attackSpeed.text = GetDPS(data.GetTotalDamage(), data.StartAttackSpeed);
        _price.text = data.StartPrice.ToString();
        ShowAttackType(data.AttackType);
    }

    private string GetTotalAttackSpeed(float attackSpeed)
    {
        if (attackSpeed <= 0f || float.IsNaN(attackSpeed) || float.IsInfinity(attackSpeed))
            return "-";

        float attacksPerSecond = 1f / attackSpeed;
        return attacksPerSecond.ToString("0.0", CultureInfo.InvariantCulture);
    }

    private string GetDPS(float damage, float attackSpeed)
    {
        // StartAttackSpeed — интервал между атаками в секундах,
        // поэтому DPS = урон за атаку / интервал.
        if (damage <= 0f || float.IsNaN(damage) || float.IsInfinity(damage))
            return $"{damage}";

        if (attackSpeed <= 0f || float.IsNaN(attackSpeed) || float.IsInfinity(attackSpeed))
            return $"{damage}";

        float dps = damage / attackSpeed;
        return dps.ToString("0.0", CultureInfo.InvariantCulture);
    }

    private void ShowAttackType(AttackType attackType)
    {
        SetActive(_range, false);
        SetActive(_melee, false);

        switch (attackType)
        {
            case AttackType.Range:
                SetActive(_range, true);
                SetAttackTypeSprite(_rangeSprite);
                break;
            case AttackType.Melee:
                SetActive(_melee, true);
                SetAttackTypeSprite(_meleeSprite);
                break;
            default:
                Debug.LogError(nameof(attackType), this);
                break;
        }
    }

    private void SetAttackTypeSprite(Sprite sprite)
    {
        if (_attackType == null)
        {
            Debug.LogError($"{nameof(RobotSelectorRender)}: {nameof(_attackType)} is not assigned", this);
            return;
        }

        if (sprite == null)
        {
            Debug.LogError($"{nameof(RobotSelectorRender)}: attack type sprite is not assigned", this);
            return;
        }

        _attackType.gameObject.SetActive(true);
        _attackType.enabled = true;
        _attackType.sprite = sprite;
    }

    private void SetActive(TMP_Text text, bool active)
    {
        if (text != null)
            text.gameObject.SetActive(active);
    }

    private void SetActive(Image image, bool active)
    {
        if (image != null)
            image.gameObject.SetActive(active);
    }
}