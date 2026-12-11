using TMPro;
using UnityEngine;

public class CreaturePanel : MonoBehaviour
{

    [SerializeField] TMP_Text HealthTxT;

    public void SetData(Creature creature)
    {
        HealthTxT.text = "Energy: " + creature.Energy.ToString();
    }
}
