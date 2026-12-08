using UnityEngine;

public class Plant : IFood,ISimulationed
{
  int TimeToGrow;
  public int timer;

  public FoodType Type { get; }
  public bool CanBeEaten { get; private set;}
  public int Amount {get;}
  public int Eat()
  {
    if(!CanBeEaten) return 0;
    return Amount;
  } 

  void Growen()
  {
     CanBeEaten = true;  
  }

  public void UpdateTime()
  {
      timer++;

      if(timer > TimeToGrow)
        {
            Growen();
        }
  }

  public void Set(PlantSO data)
  {
    SimulationManager.Instance.AddObject(this);
  }

  public void Simulate()
  {
    timer++;

    if(timer >= TimeToGrow)
    {
      Growen();
      SimulationManager.Instance.RemoveObject(this);
    }
  }
  
}
