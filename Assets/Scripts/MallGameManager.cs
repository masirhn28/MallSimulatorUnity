using UnityEngine;
public class MallGameManager : MonoBehaviour
{
    public static MallGameManager Instance { get; private set; }
    [SerializeField] int startingCash = 500;
    public int Cash { get; private set; }
    void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this; Cash = startingCash;
    }
    public void AddCash(int amount)
    {
        if (amount <= 0) return;
        Cash += amount;
        Debug.Log("Transaksi mall +Rp" + amount + " | Saldo Rp" + Cash);
    }
}
