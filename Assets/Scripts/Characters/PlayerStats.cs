using Unity.VisualScripting;
using UnityEngine;
using static Humanizer.In;

public class PlayerStats : MonoBehaviour
{
    [SerializeField] private CharacterBase characterBase;


    [Header("Stats")]
    [SerializeField] private float MaxHealth;
    [SerializeField] private float CurrentHealth;
    [SerializeField] private float RegenerationHealth;
    [SerializeField] private float Armor;
    [SerializeField] private float MoveSpeed;
    //public float Might;
    //public float Area;
    //public float AttackSpeed;
    //public float Duration;
    //public float Amount;
    //public float Cooldawn;
    //public float Luck;
    //public float Growth;
    //public float Greed;
    //public float Curse;
    //public float Magnet;
    //public float Revival;
    //public float Reroll;
    //public float Skip;
    //public float Banish;

    public float CurrentHealthPlayer
    {
        get
        {
            return CurrentHealth;
        }
        set
        {
            CurrentHealth = value;
            if (CurrentHealth <= 0) //TODO: Доделать логику смерти игрока (нормально ли то, что проверка и вызов метода происходит в свойстве?)
            {
                Death();
            }
            //UIManager.Instance.UpdateHealthSlider(CurrentHealth, MaxHealth); //TODO: Реализовать отображение игрока и изменять его
        }
    }


    private int currentExperience = 0;
    public int maxExperience = 100;

    private int currentLevel = 1;
    private int maxLevel = 100;


    
    private void Start()
    {
        characterBase = GetComponent<CharacterBase>();
        MaxHealth = characterBase.CharacterData.MaxHealth;
        CurrentHealth = MaxHealth;
        RegenerationHealth = characterBase.CharacterData.RegenerationHealth;
        Armor = characterBase.CharacterData.Armor;
        MoveSpeed = characterBase.CharacterData.MoveSpeed;


        UIManager.Instance.UpdateSlider(currentExperience, maxExperience, currentLevel);
    }

    private void Update()
    {

        if (CurrentHealth < MaxHealth)
        {
            CurrentHealth += RegenerationHealth * Time.deltaTime;
            CurrentHealth = Mathf.Min(CurrentHealth, MaxHealth);
        }


    }



    public void Death()
    {
       Destroy(gameObject);
    }
    public void Heal(float amount)
    {
        CurrentHealth = Mathf.Min(MaxHealth, CurrentHealth + amount);
    }
    //public void RecalculateStats()
    //{
    //    foreach (var item in InventorySystem.Instance.PassiveItemsList)
    //    {
    //        if (item == null) continue;
    //        MaxHealth = item.GetMaxHealthBonus();
    //        RegenerationHealth = item.GetRegenerationHealthBonus();
    //        Armor = item.GetArmorBonus();
    //        MoveSpeed = item.GetMoveSpeedBonus();
    //    }


    //    CurrentHealth = Mathf.Min(CurrentHealth, MaxHealth);
    //}

    // Итог = базовое значение персонажа + сумма бонусов всех пассивных предметов.
    // Могущество (Might) теперь тоже пересчитывается. При росте MaxHealth текущее здоровье увеличивается на разницу,
    // а при падении ограничивается новым максимумом.
    public void RecalculateStats()
    {
        if (characterBase == null)
        {
            characterBase = GetComponent<CharacterBase>();
        }

        CharacterData data = characterBase.CharacterData;
        float maxHealth = data.MaxHealth;
        float regenerationHealth = data.RegenerationHealth;
        float armor = data.Armor;
        float moveSpeed = data.MoveSpeed;
        //float might = data.Might;

        if (InventorySystem.Instance != null)
        {
            foreach (var item in InventorySystem.Instance.PassiveItemsList)
            {
                if (item == null) continue;
                maxHealth += item.GetMaxHealthBonus();
                regenerationHealth += item.GetRegenerationHealthBonus();
                armor += item.GetArmorBonus();
                moveSpeed += item.GetMoveSpeedBonus();
                //might += item.GetStrenghtBonus();
            }
        }

        float healthDelta = maxHealth - MaxHealth;

        MaxHealth = maxHealth;
        RegenerationHealth = regenerationHealth;
        Armor = armor;
        MoveSpeed = moveSpeed;
        //Might = might;

        if (healthDelta > 0f)
        {
            CurrentHealth += healthDelta;
        }
        CurrentHealth = Mathf.Min(CurrentHealth, MaxHealth);
    }

    public void AddExperience(int count)
    {
        if (currentExperience + count < maxExperience)
        {
            currentExperience += count;
        }
        else
        {
            if (currentLevel + 1 <= maxLevel)
            {
                currentLevel += 1;
                currentExperience = 0;
                maxExperience += 50;

                //GameManager.Instance.LevelUpBox.GetComponent<LevelUpSystem>().LevelUp();
                //LevelUpSystem.Instance.LevelUp();
                LevelUpSystemNew.Instance.ShowLevelUpScreen();
                //GameManager.Instance.LevelUpBox.transform.GetChild(0).gameObject.SetActive(true);
            }
        }
        UIManager.Instance.UpdateSlider(currentExperience, maxExperience, currentLevel);
        
        

    }

   
}
