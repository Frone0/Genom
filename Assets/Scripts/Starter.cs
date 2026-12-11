using UnityEngine;

public class Starter : MonoBehaviour
{
    [SerializeField] MapGeneration mapGeneration;
    [SerializeField] PlantsGeneration plantsGeneration;
    void Start()
    {
        mapGeneration.Generation();
        plantsGeneration.GeneratePlantsOnMap();
        CreaturesSpawner.Instance.SpawnFirstCreautures();
    }
}
