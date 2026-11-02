using UnityEngine;
using TMPro;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class BattleManager : MonoBehaviour
{
    public PlayerStatus playerStatus;

    public TMP_Text dialogueText;

    public GameObject attackButton;
    public GameObject runButton;

    public GameObject enemyinfoPanel;
    public TMP_Text enemyNameText;
    public TMP_Text enemyHPText;

    public int enemyMaxHP = 30;
    public int enemyCurrentHP;

    public int playerAttack = 10;
    public int enemyAttack = 5;

    public bool isBattleActive = false;

    public bool isGameOver = false;

    public RoomManager roomManager;

    // 재시작 버튼
    public GameObject restartButton;

    void Start()
    {
        attackButton.SetActive(false);
        runButton.SetActive(false);
        enemyinfoPanel.SetActive(false);
        restartButton.SetActive(false);
    }

    public void StartBattle()
    {
        isBattleActive = true;
        enemyCurrentHP = enemyMaxHP;

        enemyinfoPanel.SetActive(true);
        attackButton.SetActive(true);
        runButton.SetActive(true);

        enemyNameText.text = "야생개";
        UpdateEnemyHP();

        dialogueText.text =
            "* 야생개 한 마리가 나타났다!";
    }

    void UpdateEnemyHP()
    {
        enemyHPText.text = "HP: " + enemyCurrentHP + " / " + enemyMaxHP;
    }

    public void PlayerAttack()
    {
        // 전투 중이 아니거나 게임 오버라면 공격 불가
        if (!isBattleActive || isGameOver)
            return;

        // 플레이어 공격
        enemyCurrentHP = Mathf.Max(
            0, enemyCurrentHP - playerAttack
        );

        UpdateEnemyHP();

        // 적 HP가 0이면 승리
        if (enemyCurrentHP <= 0)
        {
            EndBattle("* 야생개를 쓰러뜨렸다!");
            return;
        }

        // 적의 반격
        playerStatus.TakeDamage(enemyAttack);

        // 플레이어 HP가 0이면 패배
        if (playerStatus.currentHP <= 0)
        {
            EndBattle("* 유나가 쓰러졌다...");
            return;
        }

        dialogueText.text =
            "* 유나가 " + playerAttack + "의 피해를 주었다.\n" +
            "* 야생개가 " + enemyAttack + "의 피해로 반격했다.\n" +
            "* 야생개 HP: " + enemyCurrentHP;
    }

    public void OnItemUsed()
    {
        // 전투 중이 아니거나 게임 오버라면 반격하지 않음.
        if(!isBattleActive || isGameOver)
        {
            return;
        }

        // 적의 반격
        playerStatus.TakeDamage(enemyAttack);

        // 플레이어가 쓰러졌다면 게임 오버
        if(playerStatus.currentHP <= 0)
        {
            LoseBattle();
            return;
        }

        // 적의 반격
        playerStatus.TakeDamage(enemyAttack);

        // 플레이어가 쓰러졌다면 게임 오버
        if(playerStatus.currentHP <= 0)
        {
            LoseBattle();
            return;
        }

        // 전투 대사창에 결과 표시
        dialogueText.text =
            "* 유나는 반창고를 사용했다! \n" +
            "* 유나는 30 HP를 회복했다! \n" +
            "* 야상개가 " + enemyAttack + "의 피해로 반격했다.";
    }

    void LoseBattle()
    {
        isBattleActive = false;
        isGameOver = true;

        // 전투 UI 숨기기
        attackButton.SetActive(false);
        runButton.SetActive(false);
        enemyinfoPanel.SetActive(false);

        // 게임 오버 메시지
        dialogueText.text =
            "* 유나는 쓰러졌다... \n" +
            "Game Over";

        // 재시작 버튼 표시
        restartButton.SetActive(true);

        Debug.Log("게임 오버");
    }

    public void RestartGame()
    {
        Debug.Log("게임을 처음부터 다시 시작합니다. ");

        //  현재 씬을 다시 불러오기
        SceneManager.LoadScene(
            SceneManager.GetActiveScene().buildIndex
        );
    }

    public void RunAway()
    {
        if (!isBattleActive || isGameOver)
            return;

        EndBattle("* 야생개에게서 도망쳤다.");
    }

    void EndBattle(string message)
    {
        isBattleActive = false;

        attackButton.SetActive(false);
        runButton.SetActive(false);

        dialogueText.text = message;

        // 전투 종료 후 탐험 버튼 복구
        roomManager.RestoreExplorationButtons();

        enemyinfoPanel.SetActive(false);
    }
}
