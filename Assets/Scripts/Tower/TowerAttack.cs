using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TowerAttack : MonoBehaviour
{
    public Transform SetTarget(Transform target, float radius)
    {
        if (target == null) return null;
        Collider2D[] colliders = Physics2D.OverlapCircleAll(target.position, radius);
        float maxDistance = Mathf.Infinity;
        Transform nearEnemy = null;
        foreach (Collider2D collider in colliders)
        {
            if (collider.CompareTag("Enemy"))
            {
                float distance = Vector2.Distance(target.position, collider.transform.position);
                if (distance < maxDistance)
                {
                    maxDistance = distance;
                    nearEnemy = collider.transform;
                }
            }
        }
        return nearEnemy;
    }
}
