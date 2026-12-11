using System.Collections.Generic;
using UnityEngine;

public class PlantsGeneration : MonoBehaviour
{
   

   public PlantSO[] data;

    public void GeneratePlantsOnMap()
    {
      CellsManager cellsManager = CellsManager.Instance;
       for (int x = 0; x < cellsManager._GridSize.x; x++)
       {
           for (int y = 0; y < cellsManager._GridSize.y; y++)
           {
               Cell cell = cellsManager.GetCellByCords(x,y);

                if(Random.Range(0,5) == 1)
                {
                  SpawnPlant(cell,data[Random.Range(0,data.Length)]);
                }
            
           }
       }
    }

    public void SpawnPlant(Cell cell,PlantSO plant)
    {
       if(cell == null || cell.plant != null ) return;
       Plant p = new Plant();
       p.Set(plant,cell._PlaceInGrid,this);
       cell.plant = p;
    }

    public void RemovePlant(Cell cell)
    {
      if(cell == null || cell.plant == null ) return;
      cell.plant  = null;
    }
}
