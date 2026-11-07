using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public class SavePoint : MonoBehaviour
{
    public GameObject promptUI;
    public TMP_Text promptText;

    InputAction interact;
    Transform player;

    void Start()
    {
        interact = InputSystem.actions != null ? InputSystem.actions.FindAction("Interact") : null;
        if (promptUI != null) promptUI.SetActive(false);
    }

    void OnTriggerEnter(Collider other)
    {
        if (!other.transform.root.CompareTag("Player")) return;
        player = other.transform.root;
        if (promptUI != null) promptUI.SetActive(true);
        if (promptText != null) promptText.text = "Press E to save";
    }

    void OnTriggerExit(Collider other)
    {
        if (other.transform.root != player) return;
        player = null;
        if (promptUI != null) promptUI.SetActive(false);
    }

    void Update()
    {
        if (player == null || interact == null || PauseMenu.IsPaused) return;
        if (interact.WasPressedThisFrame())
        {
            SaveSystem.Save(player);
            if (promptText != null) promptText.text = "Game saved!";
        }
    }
}
