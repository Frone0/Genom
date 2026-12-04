using UnityEngine;

public static class CellsSearch
{
    public static Cell GetCellWithFood(Cell CurrentCell,int Vision)
    {
        foreach(Cell c in CurrentCell.neigbource)
        {
            if (c == null) continue;
            if(c.Food > 5) return c;  
            
            if(Vision > 0)
            {
                foreach(Cell c1 in c.neigbource)
                {
                if(c1.Food > 5) return c1;
                }
                
            } 
        }   
        return null;
    }
}
