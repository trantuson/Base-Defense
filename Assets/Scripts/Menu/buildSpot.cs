using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class buildSpot : MonoBehaviour
{
    private GameObject currentTower; // lưu lại tower đã đặt ở spot này
    private void Update()
    {
        if (GameOver.isGameOver == true) return;
        if (Input.GetMouseButtonDown(0))
        {
            Vector3 mouseWorldPos = Camera.main.ScreenToWorldPoint(Input.mousePosition);

            // LayerMask chỉ nhận BuildSpot
            int layerMask = LayerMask.GetMask("Spot Collider");

            RaycastHit2D hit = Physics2D.Raycast(mouseWorldPos, Vector2.zero, Mathf.Infinity, layerMask);

            if (hit.collider != null && hit.collider.gameObject == this.gameObject)
            {
                // Gán spot hiện tại vào buildManager trước khi mở menu
                // để khi click vào chỗ spot nào thì sẽ spawn ra chỗ spot đó
                buildManager.Instance.SetCurrentSpot(this);

                if (currentTower == null)
                    buildManager.Instance.ShowChoseMenu(); // nếu chưa có tower thì mở menu chọn tower
                else if (currentTower != null && buildManager.Instance.upGrade <= 4)
                    buildManager.Instance.ShowUpgradeMenu(); // nếu đã có tower thì mở menu nâng cấp
                else if (buildManager.Instance.upGrade > 4)
                    buildManager.Instance.ShowShell();
            }
        }
    }
    public void SetTower(GameObject tower) // gắn tower vào buildSpot
    {
        currentTower = tower;
    }
    public GameObject GetTower() // trả về tower hiện tại của buildSpot
    {
        return currentTower;
    }
    public bool HasTower() // kiểm tra xem buildSpot có tower chưa
    {
        return currentTower != null;
    }
    public void ClearTower() // xóa thông tin tower trong buildSpot (dùng khi bán hoặc phá tower)
    {
        currentTower = null;
    }
}
