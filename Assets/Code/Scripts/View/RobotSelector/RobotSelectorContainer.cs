using System.Collections.Generic;
using UnityEngine;
using Zenject;

public class RobotSelectorContainer : MonoBehaviour
{
    [SerializeField] private RobotSelectorView _selectorView;
    [SerializeField] private Transform _container;

    [Inject] private IFactory _factory;
    [Inject] private IEnumerable<RobotData> _data;

    private void Start()
    {
        CreateSelectors();
    }

    private void CreateSelectors()
    {
        if (_selectorView == null)
        {
            Debug.LogError($"{nameof(RobotSelectorContainer)}: {nameof(_selectorView)} is not assigned", this);
            return;
        }

        if (_container == null)
        {
            Debug.LogError($"{nameof(RobotSelectorContainer)}: {nameof(_container)} is not assigned", this);
            return;
        }

        foreach (RobotData data in _data)
        {
            GameObject instance = _factory.Create(_selectorView.gameObject, parent: _container);
            instance.transform.localPosition = _selectorView.transform.localPosition;
            instance.transform.localRotation = _selectorView.transform.localRotation;
            instance.transform.localScale = _selectorView.transform.localScale;

            if (instance.TryGetComponent(out RobotSelectorView view))
                view.SetRobotName(data);
        }
    }
}
