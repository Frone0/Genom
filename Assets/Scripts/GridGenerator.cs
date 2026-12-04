using UnityEngine;



public class GridGenerator : MonoBehaviour
{
  public Vector2 _GridSize;
  public Vector2 _CellSize;
  Vector2 GridCenter;
  
  public Cell[,] _Cells;

    void Start()
    {
        _Cells = new Cell[(int)_GridSize.x,(int)_GridSize.y];

        for(int i = 0; i < _GridSize.x;i++)
        { 
            for(int j = 0; j < _GridSize.x;j++)
            {
                _Cells[i,j] = new Cell
                {
                    _PlaceInGrid = new Vector2(i, j),
                    _WorldPosition = GetWorldPositionOfCell(new Vector2(i, j))
                };
            }
        }
    }

    public Vector2 GetWorldPositionOfCell(Vector2 CellCord)
    {
        Vector2 WorldPos = GridCenter + CellCord * _CellSize;
        return WorldPos;
    }


}
