using Arch.Core;
using Arch.System;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

/* Есть следующие аттрибуты:
 * [All] - сущность должна иметь все компоненты
 * [Any] - сущность должна иметь хотя бы один компонент
 * [None] - сущность НЕ должна иметь компонент
 * 
 */


public partial class MovementSystem : BaseSystem<World, float>
{

    public MovementSystem(World world) : base(world) { }


    [Query]
    [All(typeof(Velocity), typeof(TransformRef), typeof(Rigidbody2DRef), typeof(SpriteRendererRef), typeof(EnemyTag))] // это вообще что то с чем то (непон)
    //[Any(typeof(EnemyTag), typeof(PlayerTag))] // либо такой аттрибут
    public void MovementEnemy([Data] in float deltaTime, ref Velocity velocity, ref TransformRef transformRef, ref Rigidbody2DRef rigidbody2DRef,
        ref SpriteRendererRef spriteRendererRef, ref EnemyTag enemyTag, ref AnimationState animationState)
    {
        if (GameManager.Instance.PlayerStats != null)
        {
            float randomValue = Random.Range(0.15f, 1f);

            var enemyData = enemyTag.enemyData;
            float distance = Vector2.Distance(GameManager.Instance.PlayerTransform.position, transformRef.Value.position);


            if (distance > enemyTag.enemyData.StoppingDistance)
            {
                Vector2 direction = (GameManager.Instance.PlayerTransform.position - transformRef.Value.position).normalized;
                rigidbody2DRef.Value.linearVelocity = direction * velocity.Speed; // применяем скорость к RigidBody2D
                transformRef.Value.position = rigidbody2DRef.Value.position; // обновляем трансформ
            }
            else
            {
                rigidbody2DRef.Value.linearVelocity = Vector2.zero;
            }



            if (GameManager.Instance.PlayerTransform.position.x < transformRef.Value.position.x && spriteRendererRef.Value != null)
            {
                spriteRendererRef.Value.flipX = true;
            }
            else if (GameManager.Instance.PlayerTransform.position.x > transformRef.Value.position.x && spriteRendererRef.Value != null)
            {
                spriteRendererRef.Value.flipX = false;
            }


            if (enemyData != null)
            {
                animationState.Timer += deltaTime;
                //float timePerFrame = 0.15f;

                if (animationState.Timer >= randomValue)
                {
                    animationState.Timer -= randomValue;
                    animationState.FrameIndex++;


                    if (animationState.FrameIndex >= enemyData.Sprites.Count)
                    {
                        animationState.FrameIndex = 0;
                    }

                    if (distance > enemyTag.enemyData.StoppingDistance)
                    {
                        spriteRendererRef.Value.sprite = enemyData.Sprites[animationState.FrameIndex];
                    }

                }
            }
        }



    }
}

//public partial class  SpriteAnimationSystem : BaseSystem<World, float> 
//{
//    public SpriteAnimationSystem(World world) : base(world) { }

//    [Query]
//    public void AnimationSprite
//    {

//    }

//}

public partial class KillSystem : BaseSystem<World, float>
{
    public KillSystem(World world) : base(world) { }
    private float timer = 0f;
    public override void Initialize()
    {
        base.Initialize();
        timer = float.MaxValue;
    }


    [Query]
    //[All(typeof(GameObjectRef), typeof(Health))]
    public void Kill(ref GameObjectRef goRef, ref TransformRef transformRef, ref Health health, ref EnemyTag enemyTag, Entity entity) //TODO: добавить компонент Transform и проверять дистанцию через него
    {
        if (GameManager.Instance.PlayerStats != null)
        {
            float distance = Vector2.Distance(GameManager.Instance.PlayerTransform.position, transformRef.Value.position);
            if (health.CurrentHP <= 0f)
            {
                if (goRef.Value != null)
                {
                    GameObject.Instantiate(GameManager.Instance.GreenGemObject, transformRef.Value.position, Quaternion.identity);
                    GameManager.Instance.UnregisterEntity(goRef.Value);
                    Object.Destroy(goRef.Value);
                }

                World.Destroy(entity);
            }
        }


        //// Нанесение урона игроку
        //if (distance < enemyTag.enemyData.AttackRange)
        //{
        //    if (timer >= enemyTag.enemyData.AttackDelay)
        //    {
        //        GameManager.Instance.PlayerStats.CurrentHealthPlayer -= enemyTag.enemyData.Damage;
        //        Debug.Log(GameManager.Instance.PlayerStats.CurrentHealthPlayer);
        //        timer = 0f;

        //        if (GameManager.Instance.PlayerStats.CurrentHealthPlayer <= 0) //TODO: Реализовать смерть игрока
        //        {
        //            //Object.Destroy(GameManager.Instance.PlayerGameObject); 

        //        }

        //    }
        //    else
        //    {
        //        timer += Time.deltaTime;
        //    }

        //}
        //else //TODO: Посмотреть 
        //{
        //    timer = float.MaxValue;
        //}


        // Смерть врага


    }

}
public partial class AttackSystem : BaseSystem<World, float> //TODO: Реализовать атаку для разных типов врагов
{
    public AttackSystem(World world) : base(world) { }
    private float timer = 0f;
    public override void Initialize()
    {
        base.Initialize();
        timer = float.MaxValue;
    }

    [Query]
    public void Attack(ref GameObjectRef goRef, ref Velocity velocity, ref TransformRef transformRef, ref Rigidbody2DRef rigidbody2DRef, ref EnemyTag enemyTag, Entity entity)
    {
        if (GameManager.Instance.PlayerStats != null)
        {
            float distance = Vector2.Distance(GameManager.Instance.PlayerTransform.transform.position, transformRef.Value.position);
            Vector3 direction = (GameManager.Instance.PlayerTransform.position - transformRef.Value.position).normalized;

            if (enemyTag.enemyData.EnemyType == EnemyType.Melee)
            {

            }
            else if (enemyTag.enemyData.EnemyType == EnemyType.Ranged)
            {
                if (distance < enemyTag.enemyData.AttackRanged)
                {
                    if (timer >= enemyTag.enemyData.AttackDelay) //TODO: Сделать так, чтобы противник останавливался в зависимости от своего AttackRange 
                                                                 // *AttackRange у каждой атаки может быть разный.
                    {
                        GameObject bullet = GameObject.Instantiate(enemyTag.enemyData.BulletPrefab, transformRef.Value.position, Quaternion.identity);

                        EnemyBullet enemyBullet = bullet.GetComponent<EnemyBullet>();
                        enemyBullet.Init(transformRef.Value, enemyTag.enemyData.Damage);
                        timer = 0f;


                        //var bulletEntity = GameManager.Instance.World.Create( // Создание сущности пули, ?Надо ли тут так много компонентов?
                        //    new Position { Value = transformRef.Value.position },
                        //    //new Velocity { Direction = transformRef.Value.position, Speed = 5f },
                        //    //new Rigidbody2DRef { Value = enemyTag.enemyData.BulletPrefab.GetComponent<Rigidbody2D>() },
                        //    new TransformRef { Value = transformRef.Value },
                        //    new GameObjectRef { Value = bullet },
                        //    new SpriteRendererRef { Value = enemyTag.enemyData.BulletPrefab.GetComponent<SpriteRenderer>() },
                        //    new AnimationState { Timer = 0f, FrameIndex = 0 });

                        //GameManager.Instance.RegisterEntity(bulletEntity, bullet);

                        ////GameObject bullet = GameObject.Instantiate(enemyTag.enemyData.BulletPrefab, transformRef.Value.forward, Quaternion.identity);
                        //rigidbody2DRef.Value.linearVelocity = direction * velocity.Speed;
                        ////transformRef.Value.position = rigidbody2DRef.Value.position;
                        //timer = 0f;
                        //float distanceBullet = Vector2.Distance(GameManager.Instance.PlayerTransform.transform.position, )
                        //if (transformRef.Value.position)
                        //{

                        //}

                        //bullet.transform.position += direction * 5f;




                    }
                    else
                    {
                        timer += Time.deltaTime;
                    }
                }
                else if (enemyTag.enemyData.EnemyType == EnemyType.Boss)
                {

                }
            }
        }



    }
    
}
public partial class BossPhaseSystem : BaseSystem<World, float> //TODO: Реализовать атаку для разных типов врагов
{
    public BossPhaseSystem(World world) : base(world) { }
    private float timer = 0f;
    private float timerToChangeAttack = 0f;
    private bool isMelee = false;
    private bool isRange = false;


    public override void Initialize()
    {
        base.Initialize();
        timer = float.MaxValue;
        timerToChangeAttack = float.MaxValue;
    }
    [Query]
    public void UpdateBoss(ref BossPhase bossPhase, ref Health health, ref EnemyTag enemyTag, ref Rigidbody2DRef rigidbody2DRef, ref TransformRef transformRef)
    {
        BossData data = (BossData)enemyTag.enemyData;
        Rigidbody2D rb = rigidbody2DRef.Value;

        float distance = Vector2.Distance(transformRef.Value.position, GameManager.Instance.PlayerTransform.position);
        float hpPercent = health.CurrentHP / health.MaxHealth; // вычисление в %


        // Смена фазы
        if (hpPercent <= data.AngryThreshold && bossPhase.BossState == BossState.Normal)
        {
            ChangePhase(ref bossPhase, BossState.Angry);
        }
        else if (hpPercent <= data.RageThreshold && bossPhase.BossState == BossState.Angry)
        {
            ChangePhase(ref bossPhase, BossState.Rage);
        }

        // Выбор списка атак
        List<AttackData> activeAttacks = GetAttacksForState(data, bossPhase.BossState);
        if (activeAttacks == null || activeAttacks.Count == 0) return;

        Debug.Log(bossPhase.CurrentAttackIndex);

        // Процесс атаки
        AttackData currentAttack = activeAttacks[bossPhase.CurrentAttackIndex];

        if (bossPhase.AttackTimer >= currentAttack.AttackDelay)
        {
            if (distance <= currentAttack.AttackRange)
            {
                
                BossAttack(currentAttack, enemyTag, transformRef);

                //bossPhase.AttackTimer = 0f;
                //bossPhase.CurrentAttackIndex += 1; // следующий вариант атаки
                //if (bossPhase.CurrentAttackIndex > activeAttacks.Count - 1)
                //{
                //    bossPhase.CurrentAttackIndex = 0;
                //}
            }
            else
            {
                bossPhase.AttackTimer += Time.deltaTime;

                
            }
        }
        else
        {
            bossPhase.AttackTimer += Time.deltaTime;
        }

        if (bossPhase.AttackTimer >= currentAttack.AttackDelayNext)
        {
            bossPhase.AttackTimer = 0f;
            bossPhase.CurrentAttackIndex += 1; // следующий вариант атаки
            if (bossPhase.CurrentAttackIndex > activeAttacks.Count - 1)
            {
                bossPhase.CurrentAttackIndex = 0;
            }
        }

        //if (bossPhase.BossState == BossState.Normal)
        //{
        //    if (distance < enemyTag.enemyData.AttackRangeMelee)
        //    {

        //        if (timer >= enemyTag.enemyData.AttackDelay && isMelee) //TODO: обыграть таймер, нужно менять isMelee на true если таймер подходит к AttackDelay
        //        {
        //            GameManager.Instance.PlayerStats.CurrentHealthPlayer -= enemyTag.enemyData.Damage;
        //            Debug.Log(GameManager.Instance.PlayerStats.CurrentHealthPlayer);
        //            timer = 0f;
        //            isMelee = false;
        //            GameManager.Instance.PlayerStats.CurrentHealthPlayer -= data.Damage;
        //        }
        //        else
        //        {
        //            timer += Time.deltaTime;
        //        }
        //    }

        //    if (bossPhase.BossState == BossState.Angry)
        //    {
        //        if (distance < enemyTag.enemyData.AttackRanged)
        //        {
        //            if (timerToChangeAttack >= enemyTag.enemyData.AttackDelay)
        //            {

        //            }
        //        }
        //    }
        //}
    }

    private void ChangePhase(ref BossPhase bossPhase, BossState newState) //TODO: Добавить оповещение о смене фазы босса, эффекты и т.п
    {
        bossPhase.BossState = newState;
        bossPhase.AttackTimer = 0f;
        bossPhase.CurrentAttackIndex = 0;
    }
    
    private List<AttackData> GetAttacksForState(BossData data, BossState state)
    {
        if (state == BossState.Rage) return data.RageAttacks;
        if (state == BossState.Angry) return data.AngryAttacks;
        return data.NormalAttacks;
    }
    private void BossAttack(AttackData attack, EnemyTag enemyTag, TransformRef transformRef)
    {
        switch (attack.AttackType)
        {
            case AttackType.Melee:
                GameManager.Instance.PlayerStats.CurrentHealthPlayer -= attack.AttackDamage;
                break;

            case AttackType.Ranged:
                GameObject bullet = GameObject.Instantiate(enemyTag.enemyData.BulletPrefab, transformRef.Value.position, Quaternion.identity);
                EnemyBullet enemyBullet = bullet.GetComponent<EnemyBullet>();
                enemyBullet.Init(transformRef.Value, enemyTag.enemyData.Damage);
                break;
        }
    }

}






