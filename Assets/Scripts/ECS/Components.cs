using Arch.Core;
using UnityEngine;

public struct Position
{
    public Vector2 Value;
}

public struct Velocity
{
    public Vector2 Direction;
    public float Speed;
}
public struct Health
{
    public float MaxHealth;
    public float CurrentHP;
}
public struct BossPhase
{
    public BossState BossState;
    public float AttackTimer;
    public int CurrentAttackIndex;
}



// Мосты к Unity
public struct TransformRef
{
    public Transform Value;
}

public struct Rigidbody2DRef
{
    public Rigidbody2D Value;
}

public struct GameObjectRef
{
    public GameObject Value;
}
public struct SpriteRendererRef
{
    public SpriteRenderer Value;
    public float timer;
}
public struct AnimationState
{
    public float Timer;
    public int FrameIndex;
}

// Теги
public struct PlayerTag { }
public struct EnemyTag
{
    public EnemyData enemyData;
}


public enum EnemyType
{
    Melee,
    Ranged,
    Boss
}
public enum BossState
{
    Normal = 1,
    Angry = 2,
    Rage = 3
}
public enum AttackType
{
    Melee,
    Ranged,
}