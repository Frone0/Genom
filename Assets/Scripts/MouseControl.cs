using UnityEngine;
using UnityEngine.InputSystem;

public class MouseControl : MonoBehaviour
{
    void Update()
    {
        if(Mouse.current.rightButton.wasPressedThisFrame)
        {
        Vector2 ScreenPos = Mouse.current.position.ReadValue();
        Vector3 ClikckPos = Camera.main.ScreenToWorldPoint(ScreenPos);

        ClikckPos.z = 0;

        Cell ChosedCell = CellsManager.Instance.GetCell(ClikckPos);
        if(ChosedCell == null) return;

        Debug.Log(ClikckPos);
        UIManager.Instance.SetCellPanel(ChosedCell);

        if(ChosedCell.CreatureInCell == null) return;
        UIManager.Instance.SetCreaturePanel(ChosedCell.CreatureInCell);

        }
    }
}
