using UnityEngine;
using UnityEngine.Tilemaps;

[CreateAssetMenu(fileName = "PlantSO", menuName = "Scriptable Objects/PlantSO")]
public class PlantSO : ScriptableObject
{
   public string NameOfPlant;
   public int TimeToGrow;
   public int FoodAmount;
   public int TimeToSpread;

   public TileBase Tile;

}
