using System.Collections.Generic;
using Unity.Mathematics;
using UnityEngine;
using System;

public class Creature : MonoBehaviour
{
    public float Age;
    public float Mass;
    public float Health;
    public float MaxHealth;
    public float Fullness;
    public float MaxFullness;
    public float Energy;
    public float MaxEnergy;
    public float Strenght;
    public bool ReproductionByDivision = true;
    public bool IsPhotosynosis;
    public int Vision;
    [NonSerialized] public Cell CurrentCell;
    [NonSerialized] public Cell PreviusCell;
    public FoodType FoodCanEat;

    public Genom Genom = new Genom();

    Color color; //Red - More MaxEnergy, Green - More MaxHp, Blue - Strenght

    public void GetGenomsFromParents(List<float> gen1,List<float> gen2)
    {
        for(int i = 0; i < Genom.Gen.Count;i++)
        {
            Genom.Gen[i] = (gen1[i] + gen2[i]) / 2;
        }
    }



    public void SetValuesFromGenom()
    {
        MaxHealth = Genom.Gen[0];
        MaxEnergy = Genom.Gen[1];
        Strenght = Genom.Gen[2];

        IsPhotosynosis = Genom.Gen[3] > 0;
    }

    public void SetColor()
    {
        float red = MaxEnergy + (IsPhotosynosis ? -30 : 30);
        float green = MaxHealth + (IsPhotosynosis ? 30 : -30);
        float blue = Strenght;

        color = new Color(
        Mathf.InverseLerp(-225, 225, red),
        Mathf.InverseLerp(-225, 225, green),
        Mathf.InverseLerp(-225, 225, blue));
    }

    public void SetCurrentCell()
    {
        CurrentCell = CellsManager.Instance.GetCell(transform.position);

        if(PreviusCell == null)
        if(CurrentCell != PreviusCell)
        {
        CurrentCell.CreatureInCell = this;
        if (PreviusCell != null) PreviusCell.CreatureInCell = null;

        PreviusCell = CurrentCell;
        }
    }

    public void ChangeFullness(int Amount)
    {
        Fullness = math.clamp(Fullness + Amount,0,MaxFullness);
    }

    public void Eat(IFood food)
    {
        int Amount = food.Eat();

        Fullness += (int)(Amount / 1.2);
        Energy += Amount * 1.5f;
        Mass += Amount;
    }

    public IFood GetMyTypeFood(Cell cell)
    {
        if(FoodCanEat == FoodType.Plant && cell.plant != null)
        {
          return cell.plant;
        }

        return null;
    }

    public void ChangeEnergy(float Amount)
    {
        Energy = math.clamp(Energy + Amount,0,MaxEnergy);
    }

    public void ChangeAge(int Amount)
    {
        Age += Amount;
    }

    public void GainMass(int Amount)
    {
        Mass += Amount;
    }

    public void ChangeHealth(int Amount)
    {
        Health += Amount;
    }
}
