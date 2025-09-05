using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Bullet : MonoBehaviour
{
    [SerializeField] private EnemyData enemyData;
    [SerializeField] private GameObject target;

    public void SetTarget(GameObject target)
    {
        this.target = target;
        Debug.Log("Bullet got target: " + target.name);
    }
    private void Update()
    {
        MoveToTarget();
    }
    public void MoveToTarget()
    {
        if (target != null)
        {
            Vector3 direction = (target.transform.position - transform.position).normalized;
            transform.position += direction * enemyData.speedAttack * Time.deltaTime;
        }
        else
        {
            Destroy(gameObject);
        }
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Tower"))
        {
            TowerHealth towerHealth = collision.GetComponent<TowerHealth>();
            if (towerHealth != null)
            {
                towerHealth.TakeDamage(enemyData.damage);
            }
            Destroy(gameObject);
        }
        else if (collision.CompareTag("Castle"))
        {
            CastleHealth castleHealth = collision.GetComponent<CastleHealth>();
            if (castleHealth != null)
            {
                castleHealth.TakeDamage(enemyData.damage);
            }
            Destroy(gameObject);
        }
    }
}
