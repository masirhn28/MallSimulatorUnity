using UnityEngine;
using UnityEngine.UI;
public class PlayerInteractor : MonoBehaviour
{
    [SerializeField] Camera playerCamera;
    [SerializeField] float interactDistance = 3f;
    [SerializeField] Text hintText;
    void Update()
    {
        bool target = playerCamera != null &&
            Physics.Raycast(playerCamera.transform.position, playerCamera.transform.forward, out RaycastHit hit, interactDistance) &&
            hit.collider.GetComponentInParent<CashierPoint>() != null;
        if (hintText != null) hintText.text = target ? "KASIR TERDETEKSI — tekan INTERAKSI" : "Jelajahi mall";
        if (target && !Application.isMobilePlatform && Input.GetKeyDown(KeyCode.E)) Interact();
    }
    public void Interact()
    {
        if (playerCamera == null) return;
        if (Physics.Raycast(playerCamera.transform.position, playerCamera.transform.forward, out RaycastHit hit, interactDistance))
        {
            CashierPoint cashier = hit.collider.GetComponentInParent<CashierPoint>();
            if (cashier != null) cashier.ProcessSale();
        }
    }
}
