using System.Collections.Generic;
using Unity.VisualScripting;

public class Creature
{
    float Health;
    float MaxHealth;
    float Fullness;
    float MaxFullness;
    float Energy;
    float MaxEnergy;
    float AttackCount;
    bool ReproductionByDivision;
    Genom Genom;

    Color color;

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
    }
   
}
