using UnityEngine;
using UnityEngine.InputSystem;

public class MouseholeTeleport : MonoBehaviour
{
    public Transform destination;
    public string roomNameOverride = "";   // leave empty to use the RoomZone's name
    public float heightOffset = 1f;
    public string requiredFlag = "";        // e.g. "Kitchen": hole works only after this
    public string blockedMessage = "Something is blocking the way...";

    static int lastTeleportFrame = -1;
    InputAction interact;
    bool inRange;

    void Start()
    {
        if (InputSystem.actions != null)
            interact = InputSystem.actions.FindAction("Interact");

        // Reuse the destination your teammate already set on each hole
        if (destination == null)
        {
            var old = GetComponent<Mousehole>();
            if (old != null) destination = old.destination;
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.transform.root.CompareTag("Player")) inRange = true;
    }

    void OnTriggerExit(Collider other)
    {
        if (!other.transform.root.CompareTag("Player")) return;
        inRange = false;
        if (InteractPrompt.Instance != null) InteractPrompt.Instance.Hide(this);
    }

    void Update()
    {
        if (!inRange || destination == null) return;

        bool busy = PauseMenu.IsPaused || DayResultsScreen.IsOpen || DialogueBox.IsOpen
                    || InventoryMenu.IsOpen || MapMenu.IsOpen || ShopMenu.IsOpen || BugReporter.IsOpen;
        if (busy)
        {
            if (InteractPrompt.Instance != null) InteractPrompt.Instance.Hide(this);
            return;
        }

        if (requiredFlag != "" && !WorldFlags.Has(requiredFlag))
        {
            if (InteractPrompt.Instance != null) InteractPrompt.Instance.Show(this, blockedMessage);
            return;
        }

        if (InteractPrompt.Instance != null) InteractPrompt.Instance.Show(this, BuildMessage());

        if (interact != null && interact.WasPressedThisFrame() && Time.frameCount != lastTeleportFrame)
            Teleport();
    }

    string BuildMessage()
    {
        var zone = RoomZone.At(destination.position);
        string room = roomNameOverride != "" ? roomNameOverride
                    : zone != null ? zone.roomName : "next room";

        bool toHome = zone != null && !zone.dayTimerRuns;
        var fm = FoodManager.Instance;

        if (toHome && fm != null && fm.DayActive)
            return $"Press E to go to the {room}\n<color=#FF7A6B><size=80%>Warning: this will end the day!</size></color>";
        return $"Press E to go to the {room}";
    }

    void Teleport()
    {
        var player = Player.instance;
        if (player == null) return;

        lastTeleportFrame = Time.frameCount;   // stops the hole at the destination firing on the same press

        var cc = player.GetComponent<CharacterController>();
        if (cc != null) cc.enabled = false;
        player.transform.SetPositionAndRotation(destination.position + Vector3.up * heightOffset, destination.rotation);
        if (cc != null) cc.enabled = true;
        Physics.SyncTransforms();

        inRange = false;
        if (InteractPrompt.Instance != null) InteractPrompt.Instance.Hide(this);
        if (MetricsTracker.Instance != null) MetricsTracker.Instance.Event("Mousehole to " + destination.name);
    }

    public string DestinationRoomName()
    {   
        if (roomNameOverride != "") return roomNameOverride;
        var zone = destination != null ? RoomZone.At(destination.position) : null;
        return zone != null ? zone.roomName : "?";
    }

    public bool IsBlocked => requiredFlag != "" && !WorldFlags.Has(requiredFlag);
}
