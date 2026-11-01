using UnityEngine;

public class BattleManager : MonoBehaviour
{
    // 전투 중인지 확인
    public bool isBattleActive = false;

    // 적 정보
    public int enemyMaxHP = 30;
    public int enemyCurrentHP;

    // 플레이어 기본 공격력
    public int playerAttack = 10;

    // 적 기본 공격력
    public int enemyAttack = 5;

    // 기존 플레이어 상태 시스템
    public PlayerStatus playerStatus;

    // 전투 시작
    public void StartBattle()
    {
        isBattleActive = true;
        enemyCurrentHP = enemyMaxHP;

        Debug.Log("전투 시작! 야생개가 나타났다!");
        Debug.Log("적 HP: " + enemyCurrentHP);
    }

    public void PlayerAttack()
    {
        if (!isBattleActive)
        {
            return;
        }

        enemyCurrentHP -= playerAttack;
        enemyCurrentHP = Mathf.Max(0, enemyCurrentHP);

        Debug.Log("플레이어 공격! 적 HP: " + enemyCurrentHP);

        if(enemyCurrentHP <= 0)
        {
            WinBattle();
            return;
        }

        EnemyAttack();
    }

    // 적 공격
    void EnemyAttack()
    {
        playerStatus.TakeDamage(enemyAttack);

        Debug.Log("적의 반격! 플레이어 HP: " + playerStatus.currentHP);

        if(playerStatus.currentHP <= 0)
        {
            LoseBattle();
        }
    }

    // 전투 승리
    void WinBattle()
    {
        isBattleActive = false;
        Debug.Log("전투 승리!");
    }

    // 전투 패배
    void LoseBattle()
    {
        isBattleActive = false;
        Debug.Log("전투 패배...");
    }

    // 도망
    public void RunAway()
    {
        if (!isBattleActive)
        {
            return;
        }

        isBattleActive = false;
        Debug.Log("전투에서 도망쳤다.");
    }
}
