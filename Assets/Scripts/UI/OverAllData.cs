using TMPro;
using UnityEngine;

public class OverAllData : MonoBehaviour
{
    [SerializeField] TMP_Text _TotalTxT;
 
    public void SetData(int total)
    {
        _TotalTxT.text = "Total: " + total.ToString();
    }
}
