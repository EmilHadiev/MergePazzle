using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using Zenject;

public class RobotSelectorView : MonoBehaviour, IPointerDownHandler
{
    [SerializeField] private RobotsName _robotName;
    [SerializeField] private Image _robotImage;

    [Inject] private IRobotSeter _seter;
    private IRobotData _data;

    private void OnValidate()
    {
        _robotImage ??= GetComponent<Image>();
    }

    public void SetRobotName(IRobotData data)
    {
        _data = data;
        _robotImage.sprite = data.Sprite;
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        _seter.SetRobot(_data.RobotName);
    }
}
