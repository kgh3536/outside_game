using UnityEngine;
using TMPro;
using System;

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

    // 유나가 피해를 입었을 때 발생하는 이벤트
    public event Action<int> OnDamaged;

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
    }

    public void TakeDamage(int damage)
    {
        // 0 이하의 피해는 무시
        if (damage <= 0 || currentHP <= 0)
            return;

        // 실제 피해 적용
        int previousHP = currentHP;

        currentHP = Mathf.Max(0, currentHP - damage);

        // HP 텍스트 갱신
        UpdateHP();

        // 실제 감소한 HP 계산
        int actualDamage = previousHP - currentHP;

        // 피해가 발생했다면 이벤트 실행
        if (actualDamage > 0)
        {
            OnDamaged?.Invoke(actualDamage);
        }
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

        // 경험치가 충분하면 레벨 업
        while(currentExp >= expToNextLevel)
        {
            currentExp -= expToNextLevel;

            playerLevel++;

            UpdateLevel();

            // 다음 레벨업 필요 경험치 증가
            expToNextLevel += 15;
        }

        Debug.Log("현재 경험치: " + currentExp + " / " + expToNextLevel);
    }


    public void RefreshStatusUI()
    {
        UpdateHP();
        UpdateLevel();
    }

}
