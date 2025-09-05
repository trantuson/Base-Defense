using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class EnemyHealth : MonoBehaviour
{
    AudioManager audioManager;
    [SerializeField] private EnemyData enemyData;
    [SerializeField] private Image fillImage;
    [SerializeField] private int currentHealth;

    Animator animator;
    private void Start()
    {
        audioManager = GameObject.FindGameObjectWithTag("Audio").GetComponent<AudioManager>();

        animator = GetComponent<Animator>();

        currentHealth = enemyData.health;
    }
    public void TakeDamage(int damage)
    {
        currentHealth -= damage;
        currentHealth = Mathf.Clamp(currentHealth, 0, enemyData.health);
        UpdateBar();
        if (currentHealth <= 0) 
        {
            Die();
        }
    }
    protected void Die()
    {
        audioManager.PlaySFX(audioManager.dieClip);
        FindObjectOfType<UIManager>().AddGold(enemyData.goldReward);
        StartCoroutine(WaitForDeath());
        animator.SetBool("Death",true);
    }
    protected void UpdateBar()
    {
        float amount = (float)currentHealth / enemyData.health;
        fillImage.fillAmount = amount;
    }
    IEnumerator WaitForDeath()
    {
        yield return new WaitForSeconds(0.5f);
        Destroy(gameObject);
    }
}
