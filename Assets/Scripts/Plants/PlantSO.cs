using UnityEngine;

[CreateAssetMenu(fileName = "PlantSO", menuName = "Scriptable Objects/PlantSO")]
public class PlantSO : ScriptableObject
{
   public string NameOfPlant;
   public int TimeToGrow;
   public int FoodAmount;
   public int TimeToSpread;

}
