using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BulletSpawner : MonoBehaviour
{
    AudioManager audioManager;
    [SerializeField] private GameObject target;
    [SerializeField] private GameObject bulletPrefab;
    [SerializeField] private Transform pointSpawn;
    [SerializeField] private float radiusAttack = 4f;
    private void Start()
    {
        audioManager = GameObject.FindGameObjectWithTag("Audio").GetComponent<AudioManager>();
        //target = GameObject.FindGameObjectWithTag("Tower");
        StartCoroutine(BulletSpawn());
    }
    IEnumerator BulletSpawn()
    {
        while (true)
        {
            if (target == null || target.Equals(null))
            {
                DistanceWithTower(radiusAttack);
            }
            if (target != null)
            {
                float distance = Vector2.Distance(target.transform.position, transform.position);
                Vector3 direction = (target.transform.position - transform.position).normalized;
                float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
                Quaternion rotation = Quaternion.Euler(0, 0, angle);
                if(distance <= radiusAttack)
                {
                    
                    GameObject bulletInstan = Instantiate(bulletPrefab, pointSpawn.position, rotation);
                    audioManager.PlaySFX(audioManager.bulletClip);
                    Bullet bullet = bulletInstan.GetComponent<Bullet>();
                    bullet.SetTarget(target);
                }
            }
            yield return new WaitForSeconds(1f);
        }
    }
    public GameObject DistanceWithTower(float radius)
    {
        Collider2D[] distance = Physics2D.OverlapCircleAll(transform.position, radius, LayerMask.GetMask("Tower"));
        //GameObject tagget = null;
        foreach (Collider2D col in distance)
        {
            if (col.CompareTag("Tower"))
            {
                TowerHealth th = col.GetComponent<TowerHealth>();
                if (th != null && th.currentHealth > 0)
                {
                    target = col.gameObject;
                    return target;
                }
            }
            else if (col.CompareTag("Castle"))
            {
                CastleHealth ch = col.GetComponent<CastleHealth>();
                if (ch != null && ch.currentHealth > 0)
                {
                    target = col.gameObject;
                    return target;
                }
            }
        }
        target = null;
        return target;
    }
}
