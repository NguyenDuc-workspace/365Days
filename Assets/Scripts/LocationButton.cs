using UnityEngine;
using UnityEngine.UI;

public class LocationButton : MonoBehaviour
{
    public LocationData locationData; // Kéo file địa điểm (Nhà, Công ty...) vào đây

    // Gắn script này vào nút, sau đó kéo sự kiện OnClick vào hàm này
    public void OnClick()
    {
        // Gọi GameManager để chuyển địa điểm
        if (GameManager.Instance != null && locationData != null)
        {
            GameManager.Instance.GoToLocation(locationData);

            // Tự động đóng bản đồ sau khi chọn xong
            // Tìm MapController trong scene để đóng (Cách nhanh nhất)
            MapController mapCtrl = FindFirstObjectByType<MapController>();
            if (mapCtrl != null) mapCtrl.ToggleMap();
        }
        else
        {
            Debug.LogError("Thiếu LocationData hoặc GameManager chưa chạy!");
        }
    }
}