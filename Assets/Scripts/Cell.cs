using UnityEngine;
using System;

[Serializable]
public class Cell
{
    public Vector2Int _PlaceInGrid;
    public Vector2 _WorldPosition;
    public float _Temperature;
    public bool _Ocupied;
    public Color _CellColor;
    public CellType cellType;
    public int Food;
    [NonSerialized] public Cell[] neigbource = new Cell[9];

    public void SetColor()
    {
        float red = _Temperature;
    }
}

