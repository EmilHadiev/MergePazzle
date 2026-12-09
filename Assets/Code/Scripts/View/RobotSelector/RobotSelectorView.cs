using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using Zenject;

[RequireComponent(typeof(RobotSelectorRender))]
public class RobotSelectorView : MonoBehaviour, IPointerDownHandler
{
    [SerializeField] private RobotsName _robotName;
    [SerializeField] private Image _robotImage;
    [SerializeField] private Image _background;

    [Inject] private IRobotSeter _seter;
    private IRobotData _data;

    public event Action Selected;

    public void SetRobotName(IRobotData data)
    {
        _data = data;
        _robotImage.sprite = data.Sprite;
        HideBackground();
    }

    public void HideBackground()
    {
        _background.enabled = false;
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        _seter.SetRobot(_data.RobotName, _data.StartPrice);
        Selected?.Invoke();
        _background.enabled = true;
    }
}
