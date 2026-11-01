using UnityEngine;
using TMPro;

public class PlayerStatus : MonoBehaviour
{
    public TMP_Text hpText;

    public int maxHP = 100;
    public int currentHP = 100;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        UpdateHP();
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
    // Update is called once per frame
    void UpdateHP()
    {
        hpText.text = "HP: " + currentHP + "/" + maxHP;
    }
}
