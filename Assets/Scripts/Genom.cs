using System.Collections.Generic;
using UnityEngine;

public class Genom
{
  public List<float> Gen = new List<float>();

  public void SetRandomValues()
  {
    Gen.Clear();
    for(int i = 0; i < 10;i++)
    {
      Gen.Add(Random.Range(-10,10));
    }
  }

    public void CopeGenomWithMutations(List<float> gen)
    {
      Gen.Clear();
      for(int i = 0; i < Gen.Count;i++)
      {
      Gen.Add(gen[i] + Random.Range(-0.1f,0.1f));
      }
    }

  public void ConnectGenoms()
  {
      
  }

}
