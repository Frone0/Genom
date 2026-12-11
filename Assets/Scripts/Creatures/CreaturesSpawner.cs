using Unity.VisualScripting;
using UnityEngine;

public class CreaturesSpawner : MonoBehaviour
{
    public static CreaturesSpawner Instance;
    [SerializeField] GameObject CreaturePrefab;

    void Awake()
    {
        Instance = this;
    }

    public void SpawnFirstCreautures()
    {
        for(int i = 0; i < 3; i++)
        {
            Cell CellToSpawn = CellsManager.Instance.GetRandomCell();

            if(CellToSpawn.CreatureInCell == null) SpawnCreature(CellToSpawn,null);
        }
    }

    public void SpawnCreature(Cell CellToSpawn,Genom parent)
    {
        Creature creature = Instantiate(CreaturePrefab,CellToSpawn._WorldPosition,transform.rotation).GetComponent<Creature>();

        if(parent == null) {creature.SetRandomValues(); return;}
        if(parent != null) creature.SetGenom(parent.Gen);
    }
}
