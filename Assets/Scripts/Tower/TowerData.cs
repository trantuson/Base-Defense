using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "NewTowerData", menuName = "Tower/TowerData")]
public class TowerData : ScriptableObject
{
    public int health;
    public int price;
    public float attackRate;
    public int damage;
}