using UnityEngine;

public class Food
{
    public int Amount{get; private set;}
    public FoodType Type{get;}
    
    public Food(FoodType type, int amount) {Type = type; Amount = amount;}


    public int Eat()
    {
        int Eaten = Amount;
        Amount = 0;
        return Eaten;
    } 


}
