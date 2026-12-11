using System;
using Unity.Mathematics;
using UnityEngine;

public static class CellsSearch
{
     public static Cell FindNearest(Cell start,int Vision,Creature creature,Func<Cell,Creature,bool> IsMatch)
    {
        CellsManager cellsManager = CellsManager.Instance;

        Cell Best = null;
        int BestDis = int.MaxValue;
        
        for(int r = 1; r <= Vision;r++)
        {
            for(int dx = -r; dx <= r;dx++)
            {
              for(int dy = -r; dy <= r;dy++)
              {
                  if(Math.Max(math.abs(dx),math.abs(dy)) != r) continue;
                  int x = start._PlaceInGrid.x + dx;
                  int y = start._PlaceInGrid.y + dy;

                  if(x < 0 || y < 0 || x >= cellsManager._GridSize.x ||  y >= cellsManager._GridSize.y) continue;

                  Cell CurrentCell = cellsManager.GetCellByCords(x,y);
                  int distance = dx*dx + dy*dy;


                  if(IsMatch(CurrentCell,creature) && (distance < BestDis ||( distance == BestDis && UnityEngine.Random.value > 0.5)))
                  {
                      Best = CurrentCell;
                      BestDis = distance;
                  }
              }  
            }

            if(Best != null) return Best;
        }

        return null;
    }
}
