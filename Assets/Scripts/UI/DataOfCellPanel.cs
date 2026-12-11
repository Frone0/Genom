using TMPro;
using UnityEngine;

public class DataOfCellPanel : MonoBehaviour
{

    [SerializeField] TMP_Text _CellTypeTxT;
    [SerializeField] TMP_Text _FoodOnCellTxT;
 

    public void SetData(Cell cell)
    {
        _CellTypeTxT.text = "Cell type: " + CellName(cell.cellType);
        _FoodOnCellTxT.text = cell.plant != null ? cell.plant.data.NameOfPlant : "No plant";
    }

    string CellName(CellType type) => type switch
    {
        CellType.Grass => "Grass",
        CellType.Water => "Water",
        CellType.Sand => "Sand",
        _ => "No type"   
    };

}
