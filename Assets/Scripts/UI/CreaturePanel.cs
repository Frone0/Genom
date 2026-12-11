using TMPro;
using UnityEngine;

public class CreaturePanel : MonoBehaviour
{

    [SerializeField] TMP_Text EnergyTxT;
    [SerializeField] TMP_Text FullnessTxT;
    [SerializeField] TMP_Text HealthTxT;
    [SerializeField] TMP_Text AgeTxT;
    [SerializeField] TMP_Text IsPredatorTxT;

    public void SetData(Creature creature)
    {
        EnergyTxT.text = "Energy: " + Mathf.Round(creature.Energy).ToString() + "/" + Mathf.Round(creature.MaxEnergy).ToString();
        FullnessTxT.text = "Fullness: " + Mathf.Round(creature.Fullness).ToString() + "/" + Mathf.Round(creature.MaxFullness).ToString();
        HealthTxT.text = "Health: " + Mathf.Round(creature.Health).ToString() + "/" + Mathf.Round(creature.MaxHealth).ToString();
        AgeTxT.text = "Age: " + Mathf.Round(creature.Age).ToString();
        IsPredatorTxT.text = "Behaivor:" + (creature.IsPredator ? "Predator" : "Herbivore");
    }
}
