using UnityEngine;

[CreateAssetMenu(fileName = "AttackData", menuName = "Enemy/BossAttackData")]
public class AttackData : ScriptableObject
{
    public AttackType AttackType;
    public float AttackRange;
    public float AttackDelay;
    public float AttackDelayNext = 5f;
    public float AttackDamage;

}
