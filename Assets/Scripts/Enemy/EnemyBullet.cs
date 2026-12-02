using UnityEngine;

public class EnemyBullet : MonoBehaviour
{

    private Vector3 direction;
    private float enemyDamage;
    private float DistanceToPlayer {
        get
        {
            if (GameManager.Instance.PlayerGameObject != null)
            {
                return Vector3.Distance(this.transform.position, GameManager.Instance.PlayerGameObject.transform.position);
            }
            return float.MaxValue;
        }
    }
    public void Init(Transform enemyTransform, float enemyDamage)
    {
        direction = (GameManager.Instance.PlayerGameObject.transform.position - enemyTransform.position).normalized;
        this.enemyDamage = enemyDamage;
    }
    private void FixedUpdate()
    {
        transform.position += direction * Time.fixedDeltaTime * 3f;

        if (DistanceToPlayer <= 0.5f) //TODO: Сделать по умолчанию Destroy для пули (в ScriptableObject врага нужно добавить новое поле времени уничтожения снаряда)
        {
            Destroy(gameObject);
            GameManager.Instance.PlayerStats.CurrentHealthPlayer -= enemyDamage; //TODO: Сделать логику нанесений урона игроку
            Debug.Log(GameManager.Instance.PlayerStats.CurrentHealthPlayer);

            //GameManager.Instance.UnregisterEntity(gameObject);
        }

        Destroy(gameObject, 7f); // Вместо 7f подставить bulletTimeDestroy из ScriptableObject врага
    }
}
