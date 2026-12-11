using UnityEngine;

public class UIManager : MonoBehaviour
{
    [SerializeField] DataOfCellPanel CellPanel;
    [SerializeField] CreaturePanel creaturePanel;
    public static UIManager Instance;

    void Awake()
    {
        Instance = this;
    }

    public void SetCellPanel(Cell cell)
    {
        CellPanel.SetData(cell);
    }

    public void SetCreaturePanel(Creature creature)
    {
        creaturePanel.SetData(creature);
    }
}
