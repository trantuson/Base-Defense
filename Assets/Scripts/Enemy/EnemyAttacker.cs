using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyAttacker : EnemyMoment
{
    protected override void Update()
    {
        base.Update();
        CheckTower();
    }
    protected void CheckTower()
    {
        Collider2D tower = Physics2D.OverlapCircle(transform.position,4f, LayerMask.GetMask("Tower"));
        if (tower != null)
        {
            float distan = Vector2.Distance(transform.position, tower.transform.position);
            if(distan <= 4)
            {
                isTopped = true;
                animator.SetBool("IsAttacking", true);
            }
        }
        else
        {
            isTopped = false;
            animator.SetBool("IsAttacking", false);
        }
    }
}
