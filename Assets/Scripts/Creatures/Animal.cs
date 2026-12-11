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
        SetCurrentCell();

        Metabolizm();
        ChangeAge(1);
        ControlHealt();
        Thinking();

        if(!CheckIfCanLive()) Die();
    }

    void ControlHealt()
    {
        if(Fullness <= 0) ChangeHealth(-10);
        if(Health < 100 && Fullness > 30) Health += 3;
    }

    void Metabolizm()
    {
        float EnergyChange = EnergyConsume;
        float FoodChange = FoodConsume;
        if(IsWalking) EnergyChange += Mass / 5;

        ChangeEnergy(-EnergyChange);
        ChangeFullness(-FoodChange);
        ChangeMass(-0.05f);
    }

    void Die()
    {
        CurrentCell.Meat += Mass / 1.4f;
        SimulationManager.Instance.RemoveObject(this);
        Destroy(gameObject);
    }

    void Thinking()
    {
        if(IsPredator){PredatorThink(); return;}
        if(IsHungry() && CanEat()) Eat(GetMyTypeFood(CurrentCell));
        if(HasEnergyToFindFood()) Walk(FindCellWithFood());
        if(CanDivide()) Reproduct(FindFreeCell());
    }

    void PredatorThink()
    {
        if(IsHungry() && CanEat()) EatMeat();
        if(CanHunt())Hunt();
        if(HasEnergyToFindFood()) Walk(FindCellWithFood());
        if(CanDivide()) Reproduct(FindFreeCell());
    }

    void Reproduct(Cell FreeCell)
    {
    if(FreeCell == null) return;

    CreaturesSpawner.Instance.SpawnCreature(FreeCell,Genom);
    ChangeEnergy(-35);
    ChangeFullness(-30);
    }

    bool IsHungry() {return Fullness < MaxFullness - 15;}
    bool HasEnergyToFindFood() {return Energy > MaxEnergy * 0.15;}
    bool CanDivide() {return Energy > MaxEnergy * 0.4 && Fullness > MaxFullness * 0.4;}
    bool CanReproductWithAnother(){return Energy > MaxEnergy * 0.6 && FindCellWithSameGen() != null;}
    bool CheckIfCanLive() {return Age < 50 && Health > 0 && Mass > 0;}

    Cell FindFreeCell()
    {
       return CurrentCell.GetRandomFreeNeigbourCell();
    }
    void Walk(Cell TargetCell)
    {
        if(IsWalking || TargetCell == null) return;
        TargetCell.CreatureInCell = this;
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
        Func<Cell,Creature,bool> check = (c, me) =>
        c.CreatureInCell == null &&
        (me.FoodCanEat == FoodType.Plant
        ? c.plant != null && c.plant.CanBeEaten
        : c.Meat > 0);

        Cell foodcell = CellsSearch.FindNearest(CurrentCell,Vision,this, check);

        if(foodcell != null) return foodcell;
        return FindFreeCell();
    }

    Cell FindCellWithSameGen()
    {
        Func<Cell,Creature,bool> check = (Cell,Creature) => Cell.CreatureInCell == null 
        ? false 
        : GenomSimiliarityCheck.IsSimilarGenom(Cell.CreatureInCell.Genom.Gen,Creature.Genom.Gen);

        Cell CellWithSameGen = CellsSearch.FindNearest(CurrentCell,Vision,this, check);
        return CellWithSameGen;
    }

    Creature FindTarget()
    {
         Func<Cell,Creature,bool> check = (Cell,Creature) => Cell.CreatureInCell == null
         ? false 
         : Cell.CreatureInCell.IsPredator == false; 

         Cell CellWithCreature = CellsSearch.FindNearest(CurrentCell,Vision,this, check);

         if(CellWithCreature != null) return CellWithCreature.CreatureInCell;

         return null;
    }

    bool CanHunt(){return Energy > 40 && Fullness < MaxFullness * 0.5f;}

    void Hunt()
    {
        Creature target = FindTarget();
        if(target == null) return;
        ChangeEnergy(-25);
        target.ChangeHealth(Strenght);
    }
}
