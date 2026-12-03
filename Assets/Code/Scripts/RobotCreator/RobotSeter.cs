using Cysharp.Threading.Tasks;
using UnityEngine;
using Zenject;

public class RobotSeter : MonoBehaviour, IRobotSeter
{
    [SerializeField] private RobotsName _robotName;

    [Inject] private IRobotFactory _factory;
    [Inject] private ICellDetector _detector;
    [Inject] private IRobotContainer _container;
    [Inject] private ICoinsStorage _coinsStorage;

    private int _robotPrice;

    private void OnEnable()
    {
        _detector.CellSelected += OnCellSelected;
    }

    private void OnDisable()
    {
        _detector.CellSelected -= OnCellSelected;
    }

    public void SetRobot(RobotsName name, int robotPrice)
    {
        _robotName = name;
        _robotPrice = robotPrice;
    }

    private void OnCellSelected(Cell cell)
    {
        TryCreateRobot(cell).Forget();
    }

    private async UniTask TryCreateRobot(Cell cell)
    {
        if (cell.IsFree(_robotName) && _coinsStorage.TrySpend(_robotPrice))
        {
            var robot = await _factory.CreateRobot(_robotName);
            cell.TrySet(robot.transform, robot.Deleter);
            _container.Add(robot);
        }
    }
}
