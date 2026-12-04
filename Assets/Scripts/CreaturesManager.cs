using System.Collections.Generic;
using UnityEngine;
using System.Collections;
public class CreaturesManager : MonoBehaviour
{
    public List<CreatureInterface> Creatures = new List<CreatureInterface>();

    public static CreaturesManager Instance;

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        StartCoroutine(EnergeConsumtionTimer());
    }

    IEnumerator EnergeConsumtionTimer()
    {
        while (true)
        {
            foreach(CreatureInterface c in Creatures)
            {
                c.EnergyConsumePerSec();
            }
            yield return new WaitForSeconds(1);
        }
    }
}
