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

    public float EnergyConsume;
    public float FoodConsume;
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

    public void SetGenom(List<float> gen)
    {
    Genom.Gen.Clear();
    for(int i = 0; i < gen.Count;i++)
    {
    Genom.Gen.Add(gen[i] + UnityEngine.Random.Range(-10f,10f));
    }

    SetValuesFromGenom();
    }

     public void SetRandomValues()
    {
    Genom.Gen.Clear();
    for(int i = 0; i < 10;i++)
    {
      Genom.Gen.Add(UnityEngine.Random.Range(-40,40));
    }

    SetValuesFromGenom();
    }

    public void SetValuesFromGenom()
    {
        MaxHealth = 100 + Genom.Gen[0];
        MaxEnergy = 120 + Genom.Gen[1];
        MaxFullness = 100 + Genom.Gen[2];

        Health = MaxHealth / 2;
        Energy = MaxEnergy;
        Fullness = MaxFullness / 2;

        EnergyConsume = 0.15f + MaxFullness * 0.005f * Vision / 2;
        FoodConsume = 1f + MaxHealth * 0.005f;

        Strenght = 100 + Genom.Gen[3];

        IsPhotosynosis = Genom.Gen[4] > 0;

        SetColor();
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

        SpriteRenderer sr = GetComponent<SpriteRenderer>();
        sr.color = color;
    }

    public void SetCurrentCell()
    {
        CurrentCell = CellsManager.Instance.GetCell(transform.position);

        if(CurrentCell != PreviusCell)
        {
        CurrentCell.CreatureInCell = this;
        if (PreviusCell != null) PreviusCell.CreatureInCell = null;

        PreviusCell = CurrentCell;
        }
    }

    public void ChangeFullness(float Amount)
    {
        Fullness = math.clamp(Fullness + Amount,0,MaxFullness);
    }

    public void Eat(IFood food)
    {
        int Amount = food.Eat();

        Fullness += Amount;
        Energy += Amount * 2f;
        ChangeMass(Amount / 1.1f);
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

    public void ChangeMass(float Amount)
    {
        Mass += Amount;
    }

    public void ChangeHealth(int Amount)
    {
        Health += Amount;
    }
}
