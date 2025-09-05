using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Attack : MonoBehaviour
{
    TowerAttack towerAttack;
    ArrowSpawner arrowSpawner;
    public Transform target;
    public float attackRadius = 3f;

    private void Start()
    {
        towerAttack = GetComponent<TowerAttack>();
        arrowSpawner = GetComponent<ArrowSpawner>();
    }
    private void Update()
    {
        // Nếu hiện chưa có target, hoặc target đã ra khỏi vùng
        if (target == null)
        {
            // Tìm enemy mới
            Transform nearEnemy = towerAttack.SetTarget(transform, attackRadius);
            if (nearEnemy != null)
            {
                target = nearEnemy;
                arrowSpawner.SetTarget(nearEnemy);
            }
        }
        else if (target != null && Vector2.Distance(transform.position, target.position) > attackRadius)
        {
            target = null;
            arrowSpawner.SetTarget(null);
        }
    }
}
