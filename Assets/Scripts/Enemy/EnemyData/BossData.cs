using System.Collections.Generic;
using UnityEngine;


[CreateAssetMenu(fileName = "BossData", menuName = "Enemy/Boss")]
public class BossData : EnemyData
{
    [Header("Показатели босса")]
    public float MaxHealth = 500;
    public float WalkSpeed = 4f;

    [Header("Пороги фаз в %")]
    public float AngryThreshold = 0.5f;
    public float RageThreshold = 0.25f;

    [Header("Вариации атак")]
    public List<AttackData> NormalAttacks;
    public List<AttackData> AngryAttacks;
    public List<AttackData> RageAttacks;
    
     
}
