using System;
using System.Collections;
using UnityEngine;

public class Animal : Creature, CreatureInterface
{
    bool IsWalking;
    bool HaveCellWithAnotherAnimal;

    void Start()
    {
        CreaturesManager.Instance.Creatures.Add(this);
    }
    void Update()
    {
        SetCurrentCell();

        if(IsHungry() && CanEat()) Eat(GetMyTypeFood(CurrentCell));
        if(IsStarvingAndHaveEnergy()) Walk(FindCellWithFood());
    }


    bool IsHungry()
    {
        return Fullness < MaxFullness - 10;
    }

    bool IsStarvingAndHaveEnergy() 
    {
        return Fullness < 40 && Energy > 15;
    }

    bool CanEat()
    {
        IFood food = GetMyTypeFood(CurrentCell);

        if(food == null || !food.CanBeEaten) return false;
        return Fullness + food.Amount <= MaxFullness;
    }

    public void EnergyConsumePerSec()
    {
        float EnergyChange = 0; 
        EnergyChange -= 0.2f;
        if(IsWalking)
        {
            EnergyChange -= 1f + Mass / 5; 
        }

        ChangeEnergy(EnergyChange);
        ChangeFullness(-2);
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
        Func<Cell,bool> check = c => c.Meat > 0;
        if(FoodCanEat == FoodType.Plant) 
        {
        check = c => c.plant.CanBeEaten;
        }

        
        Cell foodcell = CellsSearch.FindNearest(CurrentCell,Vision, check);

        if(foodcell != null)
        {
            return foodcell;
        }
        else
        {
            return CurrentCell.neigbource[UnityEngine.Random.Range(0,8)];
        }

    }
}
