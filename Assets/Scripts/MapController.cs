using UnityEngine;

public class MapController : MonoBehaviour
{
    public GameObject mapPanel; // Kéo cái Panel Map vào đây

    void Start()
    {
        // Mặc định ẩn bản đồ khi vào game
        if (mapPanel != null) mapPanel.SetActive(false);
    }

    // Hàm này gắn vào nút "Mở Map" và nút "Đóng Map" (X)
    public void ToggleMap()
    {
        if (mapPanel != null)
            mapPanel.SetActive(!mapPanel.activeSelf);
    }
}