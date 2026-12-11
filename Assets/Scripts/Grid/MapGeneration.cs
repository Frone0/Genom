using UnityEngine;
using UnityEngine.Tilemaps;

public class MapGeneration : MonoBehaviour
{
    [Header("Data")]
    [SerializeField] float zoom;
    [SerializeField] int sid;
    float PerlinNoiseResult;
   
    [Header("Links")]

    public Tilemap TileMap;
    [SerializeField] TileBase Water;
    [SerializeField] TileBase Ground;
    [SerializeField] TileBase Deep;
    [SerializeField] TileBase Montains;
    [SerializeField] TileBase sand;

    // Update is called once per frame
    public void Generation()
    {
        sid = Random.Range(0,999999);

        TileMap.ClearAllTiles();
        
        for(int i = 0; i < CellsManager.Instance._GridSize.x;i ++)
        {
         for(int j = 0; j < CellsManager.Instance._GridSize.y;j ++)
         {
         PerlinNoiseResult = Mathf.PerlinNoise(((float)i + sid) / zoom,((float)j + sid) / zoom);

         Vector3Int RealCords = new Vector3Int(i,j,0);

         TileBase tile = Ground;
         CellType type = CellType.Grass;

          // if(PerlinNoiseResult < 0.4f){tile = Water; type = CellType.Grass;}
          // else if(PerlinNoiseResult < 0.5f){tile = sand; type = CellType.Grass;}
          // else if(PerlinNoiseResult < 0.8){tile = Ground; type = CellType.Grass;}
          // else if(PerlinNoiseResult <= 1){tile = Montains; type = CellType.Grass;}

            TileMap.SetTile(RealCords,tile);
            CellsManager.Instance.SetCell(i,j,type);
         }
        }
    }
}
