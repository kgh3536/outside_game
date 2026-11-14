using UnityEngine;
using TMPro;

public class PlayerStatus : MonoBehaviour
{
    // HP 텍스트
    public TMP_Text hpText;

    // 최대 HP
    public int maxHP = 100;
    
    // 현재 HP
    public int currentHP = 100;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        UpdateHP();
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
}
