using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ArrowSpawner : MonoBehaviour
{
    public TowerData towerData;
    AudioManager audioManager;
    [SerializeField] private GameObject arrowPrefab;
    [SerializeField] private Transform spawnPoint;
    private Transform target;
    void Start()
    {
        audioManager = GameObject.FindGameObjectWithTag("Audio").GetComponent<AudioManager>();
        StartCoroutine(SpawnArrows());
    }
    public void SetTarget(Transform newTarget)
    {
        target = newTarget;
    }
    private IEnumerator SpawnArrows()
    {
        while (true)
        {
            if (target != null)
            {
                Vector3 direction = (target.position - spawnPoint.position);
                float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
                Quaternion rotation = Quaternion.Euler(new Vector3(0, 0, angle));

                GameObject instan = Instantiate(arrowPrefab, spawnPoint.position, rotation);
                audioManager.PlaySFX(audioManager.arrowClip);
                Arrow arrow = instan.GetComponent<Arrow>();
                if (arrow != null)
                {
                    arrow.SetTarget(target);
                }
            }
            yield return new WaitForSeconds(towerData.attackRate);
        }
    }
}
