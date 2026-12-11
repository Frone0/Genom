using TMPro;
using UnityEngine;

public class DataOfCellPanel : MonoBehaviour
{

    [SerializeField] TMP_Text _CellTypeTxT;
    [SerializeField] TMP_Text _PlantTxT;
    [SerializeField] TMP_Text _MeatTxT;
    [SerializeField] TMP_Text _TempTxT;
 

    public void SetData(Cell cell)
    {
        _CellTypeTxT.text = "Cell type: " + CellName(cell.cellType);
        _PlantTxT.text = "Plant type: " + (cell.plant != null ? cell.plant.data.NameOfPlant : "No plant");
        _MeatTxT.text = "Meat: " + Mathf.Round(cell.Meat).ToString();
    }

    string CellName(CellType type) => type switch
    {
        CellType.Grass => "Grass",
        CellType.Water => "Water",
        CellType.Sand => "Sand",
        _ => "No type"   
    };

}
