using System.Collections.Generic;
using UnityEngine;

public class RobotSelectorBackgroundContainer : MonoBehaviour
{
    private List<RobotSelectorView> _views;

    public void Add(List<RobotSelectorView> views)
    {
        _views = new List<RobotSelectorView>(views);

        foreach (RobotSelectorView view in _views)
        {
            view.Selected += OnSelected;
        }
    }

    private void OnDestroy()
    {
        foreach (RobotSelectorView view in _views)
        {
            view.Selected -= OnSelected;
        }
    }

    private void OnSelected()
    {
        foreach (RobotSelectorView view in _views)
            view.HideBackground();
    }
}