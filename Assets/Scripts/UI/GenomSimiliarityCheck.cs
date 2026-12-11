using System.Collections.Generic;
using UnityEngine;
public class GenomSimiliarityCheck : MonoBehaviour
{
    public static bool IsSimilarGenom(List<float> GenForCheck1,List<float> GenForCheck2)
    {
        for(int i = 0;i < GenForCheck1.Count;i++)
        {
        if(Mathf.Abs(GenForCheck1[i] - GenForCheck2[i]) > 0.3) return false;
        }

        return true;
    }
}
