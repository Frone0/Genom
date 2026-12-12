using UnityEngine;

public class Starter : MonoBehaviour
{
    [SerializeField] MapGeneration mapGeneration;
    [SerializeField] PlantsGeneration plantsGeneration;
    void Start()
    {
        mapGeneration.Generation();
        plantsGeneration.GeneratePlantsOnMap(7);
        CreaturesSpawner.Instance.SpawnFirstCreautures();
    }

    public void restart()
    {
        plantsGeneration.GeneratePlantsOnMap(100);
        CreaturesSpawner.Instance.SpawnFirstCreautures();
    }
}
