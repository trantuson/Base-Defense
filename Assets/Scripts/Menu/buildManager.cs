using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class buildManager : MonoBehaviour
{
    public static buildManager Instance;

    [SerializeField] public GameObject panel_ChoseMenu;
    [SerializeField] public GameObject panel_UpgradeMenu;
    [SerializeField] public GameObject panel_Shell;
    [SerializeField] private GameObject[] towerPrefabs;
    public int upGrade = 0;

    private buildSpot currentSpot;

    private void Awake()
    {
        Instance = this;
    }
    public void SetCurrentSpot(buildSpot spot) // set vị trí để spawn
    {
        currentSpot = spot;
    }
    private void ShowMenuAtSpot(GameObject panel, Vector3 spotPos)
    {
        CloseMenu(); // tắt hết menu cũ
        panel.SetActive(true);

        // Đặt panel ở ngay trên spot
        panel.transform.position = spotPos + Vector3.down;
    }
    public void ShowChoseMenu()
    {
        ShowMenuAtSpot(panel_ChoseMenu, currentSpot.transform.position);
    }
    public void ShowUpgradeMenu()
    {
        ShowMenuAtSpot(panel_UpgradeMenu, currentSpot.transform.position);
    }
    public void ShowShell()
    {
        ShowMenuAtSpot(panel_Shell, currentSpot.transform.position);
    }
    public void CloseMenu()
    {
        panel_ChoseMenu.SetActive(false);
        panel_UpgradeMenu.SetActive(false);
        panel_Shell.SetActive(false);
    }
    public void BuildTower(int index)
    {
        if (currentSpot == null) return;
        TowerData towerData = towerPrefabs[index].GetComponent<TowerHealth>().towerData;
        if(!UIManager.Instance.RemoveGold(towerData.price))
        {
            return;
        }
        GameObject tower = Instantiate(
            towerPrefabs[index],
            currentSpot.transform.position,
            Quaternion.identity
        );

        //Gán spot cho tower
        tower.GetComponent<TowerHealth>().Init(currentSpot);

        currentSpot.SetTower(tower);
        CloseMenu();
    }
    public void UpgradeTower()
    {
        upGrade ++;
        if (currentSpot != null && currentSpot.HasTower())
        {
            TowerData upgradeData = towerPrefabs[upGrade].GetComponent<TowerHealth>().towerData;

            if (!UIManager.Instance.RemoveGold(upgradeData.price))
            {
                upGrade--; // revert lại
                return;
            }

            Destroy(currentSpot.GetTower());
            GameObject upgradedTower = Instantiate(
                towerPrefabs[upGrade], // Assuming index 1 is the upgraded version
                currentSpot.transform.position,
                Quaternion.identity
            );
            currentSpot.SetTower(upgradedTower);
        }
        CloseMenu();
    }
    public void SellTower()
    {
        if (currentSpot != null && currentSpot.HasTower())
        {
            TowerData towerData = currentSpot.GetTower().GetComponent<TowerHealth>().towerData;
            UIManager.Instance.AddGold(towerData.price / 2); // hoàn trả 50% giá bán

            Destroy(currentSpot.GetTower());
            currentSpot.ClearTower();
            upGrade = 0;
        }
        CloseMenu();
    }
}
