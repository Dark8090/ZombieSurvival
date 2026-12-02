using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "Enemy_", menuName = "Enemy/Enemy")]
public class EnemyData : ScriptableObject
{
    [Header("General")]
    public EnemyType EnemyType;
    public List<Sprite> Sprites;
    
    [Header("AttackSettings")]
    public float Damage;
    public float AttackSpeed;
    public float AttackDelay;
    public float AttackRanged;
    public float AttackRangeMelee;
    public float StoppingDistance = 2f;

    [Header("Prefabs")]
    public GameObject BulletPrefab;

}
