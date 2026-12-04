using System.Collections.Generic;
using UnityEngine;

public class Genom : MonoBehaviour
{
  public List<float> Gen = new List<float>();

  public void SetRandomValues()
  {
  for(int i = 0; i < Gen.Count;i++)
  {
      Gen[i] = Random.Range(-10,10);
  }
  }

  public void ConnectGenoms()
  {
      
  }
}
