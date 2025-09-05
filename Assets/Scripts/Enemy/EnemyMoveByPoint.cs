using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyMoveByPoint : EnemyMoment
{
    private CastleHealth castle;

    protected override void Start()
    {
        base.Start();
        castle = GameObject.FindObjectOfType<CastleHealth>();
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.CompareTag("Castle"))
        {
            isTopped = true;
            animator.SetBool("Attack", true);
        }
    }
    // Hàm này sẽ được gọi từ Animation Event
    public void DealDame()
    {
        if (castle != null)
        {
            castle.TakeDamage(enemyData.damage);
        }
    }
}
