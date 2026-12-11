using System;
using System.Collections;
using UnityEngine;

public class Animal : Creature,ISimulationed
{
    bool IsWalking;
    void Start()
    {
        SimulationManager.Instance.AddObject(this);
    }
    bool CanEat()
    {
        IFood food = GetMyTypeFood(CurrentCell);
        if(food == null || !food.CanBeEaten) return false;
        return Fullness < MaxFullness;
    }
    public void Simulate()
    {
        float EnergyChange = 0; 
        EnergyChange -= 0.2f;
        if(IsWalking) EnergyChange -= 1f - Mass / 5;

        ChangeEnergy(EnergyChange);
        ChangeFullness(-2);
        ChangeAge(1);
        if(!CheckIfCanLive()) Die();
        ControlHealt();

        Thinking();
    }

    void ControlHealt()
    {
        if(Fullness <= 0) ChangeHealth(-5);
        if(Health < 100 && Fullness > 30) Health += 3;
    }

    void Die()
    {
        CurrentCell.Meat += Mass / 1.2f;
        Destroy(gameObject);
    }

    void Thinking()
    {
        SetCurrentCell();

        if(IsHungry() && CanEat()) Eat(GetMyTypeFood(CurrentCell));
        if(IsStarvingAndHaveEnergy()) Walk(FindCellWithFood());
        if(CanDivide()) Reproduct(FindFreeCell());
        
    }

    void Reproduct(Cell FreeCell)
    {
    CreaturesSpawner.Instance.SpawnCreature(FreeCell,this);
    ChangeEnergy(-10);
    ChangeFullness(-25);
    }

    bool IsHungry() {return Fullness < MaxFullness - 10;}
    bool IsStarvingAndHaveEnergy() {return Fullness < 40 && Energy > 15; }
    bool CanDivide() {return Energy > 60 && Fullness > 60;}
    bool CanReproductWithAnother()  {return Energy > 60 && FindCellWithSameGen() != null;}
    bool CheckIfCanLive() {return Age < 100 && Health > 0;}

    Cell FindFreeCell()
    {
       foreach(Cell c in CurrentCell.neigbource)
       {
           if(c.CreatureInCell == null) return c;
       }
       return null;
    }
    void Walk(Cell TargetCell)
    {
        if(IsWalking || TargetCell == null) return;
        StartCoroutine(Walking(TargetCell));
        Energy -= 3;
        IsWalking = true;
    }

    IEnumerator Walking(Cell TargetCell)
    {
        Vector3 targetpos = TargetCell._WorldPosition;
        while(Vector2.SqrMagnitude(transform.position - targetpos) > 0.1f)
        {
            transform.position = Vector2.MoveTowards(transform.position,TargetCell._WorldPosition,30 * Time.deltaTime);
            yield return null;
        }
        IsWalking = false;
    }

    Cell FindCellWithFood()
    {
        Func<Cell,Creature,bool> check = (Cell,Creature) 
        => Creature.FoodCanEat == FoodType.Plant 
        ? Cell.Meat > 0 && Cell.CreatureInCell == null 
        : Cell.plant.CanBeEaten && Cell.CreatureInCell == null;

        Cell foodcell = CellsSearch.FindNearest(CurrentCell,Vision,this, check);

        if(foodcell != null) return foodcell;
        return CurrentCell.neigbource[UnityEngine.Random.Range(0,8)];
    }

    Cell FindCellWithSameGen()
    {
        Func<Cell,Creature,bool> check = (Cell,Creature) => Cell.CreatureInCell == null 
        ? false 
        : GenomSimiliarityCheck.IsSimilarGenom(Cell.CreatureInCell.Genom.Gen,Creature.Genom.Gen);

        Cell CellWithSameGen = CellsSearch.FindNearest(CurrentCell,Vision,this, check);
        return CellWithSameGen;
    }
}
