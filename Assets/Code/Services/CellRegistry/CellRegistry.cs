using System;
using System.Collections.Generic;

public class CellRegistry
{
    private readonly List<Cell> _cells = new List<Cell>();

    public IReadOnlyCollection<Cell> Cells => _cells;

    public event Action Changed;

    public void Add(Cell cell)
    {
        if (cell == null || _cells.Contains(cell))
            return;

        _cells.Add(cell);
        Changed?.Invoke();
    }
}