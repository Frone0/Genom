using System.Collections.Generic;
using UnityEngine;

public class PlantsGeneration : MonoBehaviour
{
   CellsManager cellsManager = CellsManager.Instance;

   public PlantSO[] data;

    void GeneratePlantsOnMap()
    {
       for (int x = 0; x < cellsManager._GridSize.x; x++)
       {
           for (int y = 0; y < cellsManager._GridSize.y; y++)
           {
               Cell cell = cellsManager.GetCellByCords(x,y);

                if(Random.Range(0,3) == 1)
                {
                   Plant p = new Plant();
                   p.Set(data[Random.Range(0,data.Length)]);
                   cell.plant = p;
                }
            
           }
       }
    }
}
