using UnityEngine;

public class Animal : Creature
{
    public void Move()
    {
        SetCurrentCell();
        Energy -= 1; 


        if(Fullness < 20)
        {
            
        }
    }

    void GetFood()
    {
        CurrentCell.Food -= 5;
        ChangeFullness(5);
    }


}
