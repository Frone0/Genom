using System.Collections;
using UnityEngine;

public class Animal : Creature, CreatureInterface
{
    bool IsWalking;
    bool HaveCellWithaAnotherAnimal;
    void Start()
    {
        CreaturesManager.Instance.Creatures.Add(this);
    }
    void Update()
    {
        SetCurrentCell();
        if(CurrentCell.Food > 0)
        {
        GetFood();
        }

        if(Fullness < 40 && Energy > 15)
        {
            Walk(FindCellWithFood());
        }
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

        Cell foodcell = CellsSearch.GetCellWithFood(CurrentCell,Vision);

        if(foodcell != null)
        {
            return foodcell;
        }
        else
        {
            return CurrentCell.neigbource[Random.Range(0,8)];
        }

    }

    void GetFood()
    {
        ChangeFullness(CurrentCell.Food);
        CurrentCell.Food = 0;
    }
}
