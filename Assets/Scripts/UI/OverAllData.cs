using TMPro;
using UnityEngine;

public class OverAllData : MonoBehaviour
{

    [SerializeField] TMP_Text _TotalTxT;
 
    public void SetData(Cell cell)
    {
        _TotalTxT.text = "Total: " + 0;
    }

    string CellName(CellType type) => type switch
    {
        CellType.Grass => "Grass",
        CellType.Water => "Water",
        CellType.Sand => "Sand",
        _ => "No type"   
    };

}
