using UnityEngine;

public class Plant : IFood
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
  
}
