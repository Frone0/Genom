using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

public class PlantsGeneration : MonoBehaviour
{
   

   public PlantSO[] data;
   public Tilemap tilemap;

    public void GeneratePlantsOnMap(int chance)
    {
      CellsManager cellsManager = CellsManager.Instance;
       for (int x = 0; x < cellsManager._GridSize.x; x++)
       {
           for (int y = 0; y < cellsManager._GridSize.y; y++)
           {
              Cell cell = cellsManager.GetCellByCords(x,y);

              if(Random.Range(0,chance) == 1)
              {
                SpawnPlant(cell,data[Random.Range(0,data.Length)]);
              }
            
           }
       }
    }

    void Start()
    {
        StartCoroutine(spawnrand());
    }

    IEnumerator spawnrand()
     {
      while(true)
      {
      yield return new WaitForSeconds(2);
      GeneratePlantsOnMap(100);
      }
     }

    public void SpawnPlant(Cell cell,PlantSO plant)
    {
      if(cell == null || cell.plant != null ) return;
      Plant p = new Plant();
      p.Set(plant,cell._PlaceInGrid,this);
      Vector3Int tilecord  = new Vector3Int(cell._PlaceInGrid.x,cell._PlaceInGrid.y,0);

      tilemap.SetTile(tilecord,plant.Tile);
      cell.plant = p;
    }

    public void RemovePlant(Cell cell)
    {
      if(cell == null || cell.plant == null ) return;
       Vector3Int tilecord  = new Vector3Int(cell._PlaceInGrid.x,cell._PlaceInGrid.y,0);
      tilemap.SetTile(tilecord,null);
      cell.plant  = null;
    }
}
