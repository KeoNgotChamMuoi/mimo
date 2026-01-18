using UnityEngine;
using Cinemachine; // Cần dùng thư viện này để chỉnh Camera

public class GiantItem : MonoBehaviour
{
    public float targetScale = 2f;    // Tỉ lệ muốn phóng to
    public float targetCamSize = 3f; // Độ Zoom của Camera (càng nhỏ nhân vật càng to)

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            // 1. Phóng to nhân vật
            collision.transform.localScale = new Vector3(targetScale, targetScale, 1f);

            // 2. Ép Camera Zoom lại gần
            CinemachineVirtualCamera vcam = FindObjectOfType<CinemachineVirtualCamera>();
            if (vcam != null)
            {
                vcam.m_Lens.OrthographicSize = targetCamSize;
            }

            Debug.Log("Đã dùng Item để sửa kích thước!");
            Destroy(gameObject);
        }
    }
}