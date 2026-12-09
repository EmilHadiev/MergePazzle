using System.Collections.Generic;
using UnityEngine;
using Zenject;

[RequireComponent(typeof(RobotSelectorBackgroundContainer))]
public class RobotSelectorContainer : MonoBehaviour
{
    [SerializeField] private RobotSelectorView _selectorView;
    [SerializeField] private Transform _container;
    [SerializeField] private RobotSelectorBackgroundContainer _backgroundContainer;

    [Inject] private IFactory _factory;
    [Inject] private IEnumerable<RobotData> _data;
    [Inject] private ICombatSystem _combatSystem;

    private void OnValidate()
    {
        _backgroundContainer ??= GetComponent<RobotSelectorBackgroundContainer>();
    }

    private void Start()
    {
        CreateSelectors();
        _combatSystem.CombatEnded += Show;
        _combatSystem.CombatStarted += Hide;
    }

    private void OnDestroy()
    {
        _combatSystem.CombatEnded -= Show;
        _combatSystem.CombatStarted -= Hide;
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

        List<RobotSelectorView> views = new List<RobotSelectorView>(10);

        foreach (RobotData data in _data)
        {
            GameObject instance = _factory.Create(_selectorView.gameObject, parent: _container);
            instance.transform.localPosition = _selectorView.transform.localPosition;
            instance.transform.localRotation = _selectorView.transform.localRotation;
            instance.transform.localScale = _selectorView.transform.localScale;

            if (instance.TryGetComponent(out RobotSelectorView view))
                view.SetRobotName(data);

            if (instance.TryGetComponent(out RobotSelectorRender render))
                render.SetData(data);

            views.Add(view);
        }

        _backgroundContainer.Add(views);
    }

    private void Hide()
    {
        gameObject.SetActive(false);
    }

    private void Show()
    {
        gameObject.SetActive(true);
    }
}
