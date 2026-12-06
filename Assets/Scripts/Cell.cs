using UnityEngine;
using System;
using System.Collections.Generic;

[Serializable]
public class Cell
{
    public Vector2Int _PlaceInGrid;

    public bool CanGrowPlant;
    
    public Vector2 _WorldPosition;
    public float _Temperature;
    public bool _Ocupied;
    public Color _CellColor;
    public CellType cellType;
    public float Meat;
    public Plant plant;
    public float Fertilizers;
    [NonSerialized] public Cell[] neigbource = new Cell[9];

    public void SetColor()
    {
        float red = _Temperature;
    }
}

