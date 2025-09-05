using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class TowerHealth : MonoBehaviour
{
    [SerializeField] public TowerData towerData;
    public int currentHealth;
    [SerializeField] private Image fillImage;

    private buildSpot mySpot;
    private void Start()
    {
        currentHealth = towerData.health;
    }
    public void Init(buildSpot spot)
    {
        mySpot = spot;
    }
    public void TakeDamage(int dame)
    {
        currentHealth -= dame;
        currentHealth = Mathf.Clamp(currentHealth, 0, towerData.health);
        UpdateBar();
        if (currentHealth <= 0)
        {
            Die();
        }
    }
    private void Die()
    {
        if(mySpot != null)
        {
            mySpot.ClearTower();
        }
        Destroy(gameObject);
    }
    private void UpdateBar()
    {
        float amount = (float)currentHealth / towerData.health;
        Debug.Log("Fill Amount: " + amount);
        fillImage.fillAmount = amount;
    }
}
