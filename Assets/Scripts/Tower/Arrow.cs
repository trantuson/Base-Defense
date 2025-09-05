using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Arrow : MonoBehaviour
{
    [SerializeField] private GameObject impactEffect; // hiệu ứng tác động
    [SerializeField] private float speed = 5f;
    private Transform target;
    public void SetTarget(Transform newTarget)
    {
        target = newTarget;
    }
    void Update()
    {
        MoveToTarget();
    }
    protected void MoveToTarget()
    {
        if (target != null)
        {
            Vector3 direction = (target.position - transform.position).normalized;
            transform.position += direction * speed * Time.deltaTime;
        }
        else
        {
            Destroy(gameObject);
        }
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Enemy"))
        {
            if(impactEffect != null)
            {
                GameObject effect = Instantiate(impactEffect, transform.position, Quaternion.identity);
                Destroy(effect, 0.5f);
            }
            EnemyHealth enemyHealth = collision.GetComponent<EnemyHealth>();
            if(enemyHealth != null)
            {
                enemyHealth.TakeDamage(5);
            }
            Destroy(gameObject);
        }
    }
}
