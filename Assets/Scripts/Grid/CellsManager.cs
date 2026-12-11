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
               _Cells[x, y] = new Cell{
                _PlaceInGrid = new Vector2Int(x,y),
                _WorldPosition = TileMap.GetCellCenterWorld(new Vector3Int(x,y,0)),
               };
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
        for(int i = -1; i <= 1;i++)
        {
            for(int j = -1; j <= 1;j++)
            {
            int x = OriginCell._PlaceInGrid.x + i;
            int y = OriginCell._PlaceInGrid.y + j;

            if (x < 0 || y < 0 || x >= _GridSize.x || y >= _GridSize.y || (i == 0 && j == 0)) continue;

            OriginCell.neigbource[Count] = _Cells[x, y];
            Count++;
            }
        }
    }

    public Cell GetCell(Vector3 pos)
    {
        Vector3Int cords = TileMap.WorldToCell(pos);
        if(!IsInGrid(cords.x,cords.y)) return null;
        return GetCellByCords(cords.x,cords.y);
    }

    bool IsInGrid(int x,int y){return x >= 0 && y >= 0 && x <= _GridSize.x && y <= _GridSize.y;}

    public Cell GetCellByCords(int x,int y)
    {
         if(!IsInGrid(x,y)) return null;
         return _Cells[x,y];
    }

    public Cell GetRandomCell()
    {
        return _Cells[Random.Range(0,_GridSize.x),Random.Range(0,_GridSize.y)];
    }

}