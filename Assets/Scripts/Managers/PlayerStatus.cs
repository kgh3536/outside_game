using UnityEngine;
using TMPro;

public class PlayerStatus : MonoBehaviour
{
    // HP 텍스트
    public TMP_Text hpText;

    // Lv 텍스트
    public TMP_Text lvText;

    // 최대 HP
    public int maxHP = 100;
    
    // 현재 HP
    public int currentHP = 100;

    // "경험치 및 레벨 시스템"
    public int playerLevel = 1;
    public int currentExp = 0;
    public int expToNextLevel = 30;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        UpdateHP();
        UpdateLevel();
    }

    public void Heal(int amount)
    {
        // 음수 또는 0 회복 방지
        if(amount <= 0)
        {
            return;
        }

        // 현재 HP 회복(최대 HP 초과 방지)
        currentHP = Mathf.Min(currentHP + amount, maxHP);

        // 화면의 HP 텍스트 갱신
        UpdateHP();

        Debug.Log("HP 회복! 현재 HP: " + currentHP);
    }
    public void TakeDamage(int damage)
    {
        currentHP -= damage;

        if (currentHP < 0)
        {
            currentHP = 0;
        }

        UpdateHP();

        Debug.Log("플레이어 HP : " + currentHP);
    }

    public void TestHeal()
    {
        Heal(30);
    }
    // Update is called once per frame
    void UpdateHP()
    {
        hpText.text = "HP : " + currentHP + " / " + maxHP;
    }

    void UpdateLevel()
    {
        lvText.text = "Lv. " + playerLevel;
    }

    // 경험치 획득
    public void GainExp(int amount)
    {
        if(amount <= 0)
        {
            return;
        }

        currentExp += amount;

        Debug.Log("경험치 획득: +" + amount);

        // 경험치가 충분하면 레벨 업
        while(currentExp >= expToNextLevel)
        {
            currentExp -= expToNextLevel;

            playerLevel++;

            UpdateLevel();

            // 다음 레벨업 필요 경험치 증가
            expToNextLevel += 15;

            Debug.Log("레벨 업! 현재 레벨: " + playerLevel);
        }

        Debug.Log("현재 경험치: " + currentExp + " / " + expToNextLevel);
    }
}
