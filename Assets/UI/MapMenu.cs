using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections.Generic;

public class MapMenu : MonoBehaviour
{
    public static bool IsOpen { get; private set; }

    public GameObject panel;
    public Camera mapCamera;
    public RectTransform mapImage;
    public RectTransform playerMarker;
    public TMP_Text titleText;
    public string roomName = "Living Room";
    public RectTransform holeMarkerTemplate;
    public Color holeColor = new Color(1f, 0.6f, 0.2f);
    public Color blockedColor = new Color(0.5f, 0.5f, 0.5f);

    readonly List<GameObject> holeMarkers = new List<GameObject>();

    Transform player;
    PlayerLook playerLook;

    void Start()
    {
        panel.SetActive(false);
        IsOpen = false;
        if (mapCamera != null) mapCamera.enabled = false; // only render while the map is open
        var p = GameObject.FindGameObjectWithTag("Player");
        if (p != null) player = p.transform;
        playerLook = FindFirstObjectByType<PlayerLook>();
        if (titleText != null) titleText.text = roomName;
    }

    void Update()
    {
        if (PauseMenu.IsPaused || DayResultsScreen.IsOpen || DialogueBox.IsOpen || InventoryMenu.IsOpen || ShopMenu.IsOpen || BugReporter.IsOpen) return;

        if (Keyboard.current != null && Keyboard.current.mKey.wasPressedThisFrame)
        {
            if (IsOpen) Close();
            else Open();
        }

        if (IsOpen) UpdateMarker();
    }

    public void Open()
    {
        IsOpen = true;
        panel.SetActive(true);
        FocusOnCurrentRoom();
        ShowHoleMarkers();
        if (mapCamera != null) mapCamera.enabled = true;
        Time.timeScale = 0f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        if (playerLook != null) playerLook.enabled = false;
        UpdateMarker();
        if (MetricsTracker.Instance != null) MetricsTracker.Instance.Event("Opened map");
    }

    public void Close()
    {
        foreach (var m in holeMarkers) Destroy(m);
        holeMarkers.Clear();
        IsOpen = false;
        panel.SetActive(false);
        if (mapCamera != null) mapCamera.enabled = false;
        Time.timeScale = 1f;
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        if (playerLook != null) playerLook.enabled = true;
    }

    void UpdateMarker()
    {
        if (player == null || playerMarker == null || mapCamera == null) return;

        // Convert the player's world position to a spot on the map image
        Vector3 vp = mapCamera.WorldToViewportPoint(player.position);
        Rect r = mapImage.rect;
        playerMarker.anchoredPosition = new Vector2((vp.x - 0.5f) * r.width, (vp.y - 0.5f) * r.height);

        // Point the arrow the way the player faces
        playerMarker.localEulerAngles = new Vector3(0f, 0f, -player.eulerAngles.y);
    }

    void FocusOnCurrentRoom()
    {
        var player = Player.instance;
        if (player == null || mapCamera == null) return;

        var zone = RoomZone.At(player.transform.position);
        if (zone == null) return;

        Vector3 c = zone.transform.position;
        float top = c.y + zone.size.y / 2f;

        mapCamera.transform.position = new Vector3(c.x, top + 5f, c.z);
        mapCamera.transform.rotation = Quaternion.Euler(90f, 0f, 0f);
        mapCamera.orthographicSize = Mathf.Max(zone.size.x, zone.size.z) / 2f * 1.05f;
        mapCamera.farClipPlane = zone.size.y + 20f;

        if (titleText != null) titleText.text = zone.roomName;
    }

    void ShowHoleMarkers()
    {
        foreach (var m in holeMarkers) Destroy(m);
        holeMarkers.Clear();
        if (holeMarkerTemplate == null || mapCamera == null || Player.instance == null) return;

        var room = RoomZone.At(Player.instance.transform.position);
        Rect r = mapImage.rect;

        foreach (var hole in FindObjectsByType<MouseholeTeleport>(FindObjectsSortMode.None))
        {
            //if (room != null && RoomZone.At(hole.transform.position) != room) continue; // only this room

            Vector3 vp = mapCamera.WorldToViewportPoint(hole.transform.position);
            if (vp.z < 0f || vp.x < 0f || vp.x > 1f || vp.y < 0f || vp.y > 1f) continue;

            var marker = Instantiate(holeMarkerTemplate, holeMarkerTemplate.parent);
            marker.gameObject.SetActive(true);
            marker.anchoredPosition = new Vector2((vp.x - 0.5f) * r.width, (vp.y - 0.5f) * r.height);

            bool blocked = hole.IsBlocked;
            var img = marker.GetComponent<UnityEngine.UI.Image>();
            if (img != null) img.color = blocked ? blockedColor : holeColor;

            var label = marker.GetComponentInChildren<TMP_Text>();
            if (label != null)
                label.text = blocked ? hole.DestinationRoomName() + " (blocked)" : hole.DestinationRoomName();

            holeMarkers.Add(marker.gameObject);
        }

        playerMarker.SetAsLastSibling();   // keep the player dot on top
    }
}
