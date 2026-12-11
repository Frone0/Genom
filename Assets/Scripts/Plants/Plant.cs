using UnityEngine;
using System;

public class Plant : IFood,ISimulationed
{
  int TimeToSpread;
  int timer;
  public PlantSO data;

  PlantsGeneration plantsGeneration;

  public FoodType Type { get; }
  public bool CanBeEaten { get; private set;}
  bool IsGrowen;
  Vector2Int PositionInGrid;

  public int Eat()
  {
    if(!CanBeEaten) return 0;
    CanBeEaten = false;
    SimulationManager.Instance.RemoveObject(this);
    plantsGeneration.RemovePlant(CellsManager.Instance.GetCellByCords(PositionInGrid.x,PositionInGrid.y));
    return data.FoodAmount;
  } 

  void Growen()
  {
     CanBeEaten = true;  
     IsGrowen = true;
  }

  public void Set(PlantSO data, Vector2Int PosInGrid,PlantsGeneration generator)
  {
    SimulationManager.Instance.AddObject(this);
    PositionInGrid = PosInGrid;
    plantsGeneration = generator;

    this.data = data;
  }

  public void Simulate()
  {
    timer++;

    if(timer >= data.TimeToGrow && !IsGrowen)
    {
      Growen();
      timer = 0;
      return;
    }

    if(timer >= data.TimeToSpread)
    {
      timer = 0;
      Spread();
    }
  }

  public void Spread()
  {
    Cell me = CellsManager.Instance.GetCellByCords(PositionInGrid.x,PositionInGrid.y);
    Cell Target = me.neigbource[UnityEngine.Random.Range(0,8)];
    plantsGeneration.SpawnPlant(Target,data);
  }  


}
