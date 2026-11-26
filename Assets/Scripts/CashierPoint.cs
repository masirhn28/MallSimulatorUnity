using UnityEngine;
public class CashierPoint : MonoBehaviour
{
    [SerializeField] int saleValue = 75000;
    float nextSale;
    public void ProcessSale()
    {
        if (Time.time < nextSale) return;
        nextSale = Time.time + 1.2f;
        if (MallGameManager.Instance != null) MallGameManager.Instance.AddCash(saleValue);
    }
}
