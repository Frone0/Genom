using Unity.Mathematics;
using UnityEngine;
using UnityEngine.Tilemaps;

public enum CellType
{
    Grass,Water,Mountain,Sand
}
public class CellsManager : MonoBehaviour
{
    public Vector2Int _GridSize;
    public Cell[,] _Cells;
    public Tilemap TileMap;
    public static CellsManager Instance;
    
    void Awake()
    {
        Instance = this;

       _Cells = new Cell[_GridSize.x,_GridSize.y];

       for (int x = 0; x < _GridSize.x; x++)
       {
           for (int y = 0; y < _GridSize.y; y++)
           {
               float t = y / (float)(_GridSize.y - 1);
               _Cells[x, y] = new Cell();
           }
       }

        foreach(Cell c in _Cells)
        {
            GetNeibourceOfCell(c);
        }
    }

    public void SetCell(int x,int y,CellType type)
    {
        _Cells[x,y].cellType = type;
    }

    void GetNeibourceOfCell(Cell OriginCell)
    {
        int Count = 0;
        for(int i = -1; i < 1;i++)
        {
            for(int j = -1; j < 1;j++)
            {
            if(OriginCell._PlaceInGrid.x + i > _GridSize.x || OriginCell._PlaceInGrid.y + j > _GridSize.y || (i == 0 && j == 0)) continue;  
            OriginCell.neigbource[Count] = _Cells[OriginCell._PlaceInGrid.x + i,OriginCell._PlaceInGrid.y + j];
            Count++;
            }
        }
    }

    public Cell GetCell(Vector3 pos)
    {
        Vector3Int cords = TileMap.WorldToCell(pos);
        return _Cells[cords.x,cords.y];
    }
}