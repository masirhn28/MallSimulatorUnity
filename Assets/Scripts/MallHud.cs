using UnityEngine;
using UnityEngine.UI;
public class MallHud : MonoBehaviour
{
    [SerializeField] Text cashText;
    void Update()
    {
        if (cashText != null && MallGameManager.Instance != null)
            cashText.text = "UANG MALL  Rp" + MallGameManager.Instance.Cash.ToString("N0");
    }
}
