using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class CastleHealth : MonoBehaviour
{
    AudioManager audioManager;
    [SerializeField] private float health = 300f;
    public float currentHealth;

    [SerializeField] private Image healthBar;
    [SerializeField] private GameObject panel_GameOver;

    private void Start()
    {
        audioManager = GameObject.FindGameObjectWithTag("Audio").GetComponent<AudioManager>();
        currentHealth = health;
    }
    public void TakeDamage(float damage)
    {
        currentHealth -= damage;
        currentHealth = Mathf.Clamp(currentHealth, 0, health);
        UpdateHealthBar();
        if (currentHealth <= 0)
        {
            Die();
        }
    }
    private void Die()
    {
        audioManager.PlaySFX(audioManager.gameOverClip);
        Destroy(gameObject);
        ShowPanelGameOver();
    }
    private void UpdateHealthBar()
    {
        if (healthBar != null)
        {
            healthBar.fillAmount = currentHealth / health;
        }
    }
    protected void ShowPanelGameOver()
    {
        panel_GameOver.SetActive(true);
        Time.timeScale = 0;
        GameOver.isGameOver = true;
    }
}
