using UnityEngine;
using UnityEngine.UI;
using Zenject;

public class SceneEntryPoint : MonoBehaviour
{
    [SerializeField] private Button _startCombatButton;

    [Inject] private readonly IRobotContainer _robotContainer;
    [Inject] private readonly ICombatSystem _combatSystem;

    private void OnEnable()
    {
        _startCombatButton.onClick.AddListener(StartCombat);
        _combatSystem.CombatStarted += OnCombatStarted;
        _combatSystem.CombatEnded += OnCombatEnded;
    }

    private void OnDisable()
    {
        _startCombatButton.onClick.RemoveListener(StartCombat);
        _combatSystem.CombatStarted -= OnCombatStarted;
        _combatSystem.CombatEnded -= OnCombatEnded;
    }

    private void Start()
    {
        _combatSystem.StopCombat();
    }

    private void StartCombat() => _combatSystem.StartCombat();

    private void OnCombatStarted()
    {
        _robotContainer.SwitchState<RobotMoveState>();        
    }

    private void OnCombatEnded()
    {
        _robotContainer.SwitchState<IdleState>();
        Debug.Log("STOOOP!");
    }
}