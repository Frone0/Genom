using System.Collections.Generic;
using UnityEngine;
using System.Collections;
public class SimulationManager : MonoBehaviour
{
    public List<ISimulationed> SimulationsObjects = new List<ISimulationed>();

    public static SimulationManager Instance;

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        StartCoroutine(SimulationTimer());
    }

    int TotalCreatures;

    public void AddObject(ISimulationed obj)
    {
        SimulationsObjects.Add(obj);
        if(obj is Creature) TotalCreatures++;

        UIManager.Instance.SetOverAllDataPanel(TotalCreatures);
    }

    public void RemoveObject(ISimulationed obj)
    {
        SimulationsObjects.Remove(obj);
        if(obj is Creature) TotalCreatures--;

        UIManager.Instance.SetOverAllDataPanel(TotalCreatures);
    }

    IEnumerator SimulationTimer()
    {
        while (true)
        {
            foreach(ISimulationed s in SimulationsObjects.ToArray())
            {
                s.Simulate();
            }

            yield return new WaitForSeconds(0.1f);
        }
    }
}
