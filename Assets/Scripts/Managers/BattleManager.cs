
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

    [Header("일반 몬스터 설정")]
    public int enemyMaxHP = 30;
    public int enemyCurrentHP;

    public int playerAttack = 10;
    public int enemyAttack = 5;

    [Header("최종 보스 설정")]
    public int bossMaxHP = 60;
    public int bossAttack = 8;

    // 현재 전투 정보
    private bool isBossBattle = false;
    private string currentEnemyName;
    private int currentEnemyMaxHP;
    private int currentEnemyAttack;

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
        // 이미 전투 중이거나 게임 오버라면 실행하지 않음
        if (isBattleActive || isGameOver)
            return;

        // 현재 장소가 보스 방인지 확인
        isBossBattle =
            roomManager != null &&
            roomManager.IsMazeBossRoom();

        if (isBossBattle)
        {
            // 보스 전투 설정
            currentEnemyName = "미궁의 수호자";
            currentEnemyMaxHP = bossMaxHP;
            currentEnemyAttack = bossAttack;

            Debug.Log("최종 보스 전투 시작!");
        }
        else
        {
            // 기존 일반 몬스터 설정
            currentEnemyName = "야생개";
            currentEnemyMaxHP = enemyMaxHP;
            currentEnemyAttack = enemyAttack;

            Debug.Log("일반 몬스터 전투 시작!");
        }

        isBattleActive = true;
        enemyCurrentHP = currentEnemyMaxHP;

        enemyinfoPanel.SetActive(true);
        attackButton.SetActive(true);
        runButton.SetActive(true);

        enemyNameText.text = currentEnemyName;

        UpdateEnemyHP();

        dialogueText.text =
            "* " + currentEnemyName + "가 나타났다!";
    }

    void UpdateEnemyHP()
    {
        enemyHPText.text =
            "HP: " + enemyCurrentHP +
            " / " + currentEnemyMaxHP;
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
            // 전투 종료 전에 보스 여부 저장
            bool bossVictory = isBossBattle;

            EndBattle(
                "* " + currentEnemyName + "를 쓰러뜨렸다!"
            );

            // 최종 보스라면 출구 이동 처리
            if (bossVictory)
            {
                if (roomManager != null)
                {
                    roomManager.OnMazeBossVictory();
                }
                else
                {
                    Debug.LogError(
                        "RoomManager가 연결되지 않았습니다."
                    );
                }
            }

            return;
        }

        // 적의 반격
        playerStatus.TakeDamage(currentEnemyAttack);

        // 플레이어 HP가 0이면 게임 오버
        if (playerStatus.currentHP <= 0)
        {
            LoseBattle();
            return;
        }

        dialogueText.text =
            "* 유나가 " + playerAttack +
            "의 피해를 주었다.\n" +
            "* " + currentEnemyName + "가 " +
            currentEnemyAttack +
            "의 피해로 반격했다.\n" +
            "* " + currentEnemyName +
            " HP: " + enemyCurrentHP;
    }

    public void OnItemUsed()
    {
        // 전투 중이 아니거나 게임 오버라면 반격하지 않음
        if (!isBattleActive || isGameOver)
            return;

        // 아이템 사용 후 적의 반격은 한 번만 실행
        playerStatus.TakeDamage(currentEnemyAttack);

        if (playerStatus.currentHP <= 0)
        {
            LoseBattle();
            return;
        }

        dialogueText.text =
            "* 유나는 반창고를 사용했다!\n" +
            "* 유나는 30 HP를 회복했다!\n" +
            "* " + currentEnemyName + "가 " +
            currentEnemyAttack +
            "의 피해로 반격했다.";
    }

    void LoseBattle()
    {
        isBattleActive = false;
        isGameOver = true;
        isBossBattle = false;

        // 전투 UI 숨기기
        attackButton.SetActive(false);
        runButton.SetActive(false);
        enemyinfoPanel.SetActive(false);

        // 게임 오버 메시지
        dialogueText.text =
            "* 유나는 쓰러졌다...\n" +
            "Game Over";

        // 재시작 버튼 표시
        restartButton.SetActive(true);

        Debug.Log("게임 오버");
    }

    public void RestartGame()
    {
        Debug.Log("게임을 처음부터 다시 시작합니다.");

        SceneManager.LoadScene(
            SceneManager.GetActiveScene().buildIndex
        );
    }

    public void RunAway()
    {
        if (!isBattleActive || isGameOver)
            return;

        // 보스전에서는 도망 불가
        if (isBossBattle)
        {
            dialogueText.text =
                "* 미궁의 수호자가 퇴로를 막고 있다!\n" +
                "* 이 전투에서는 도망칠 수 없다.";

            return;
        }

        // 일반 몬스터에게서는 도망 가능
        EndBattle(
            "* 야생개에게서 도망쳤다."
        );
    }

    void EndBattle(string message)
    {
        isBattleActive = false;

        attackButton.SetActive(false);
        runButton.SetActive(false);

        dialogueText.text = message;

        enemyinfoPanel.SetActive(false);

        // 전투 종료 후 탐험 버튼 복구
        if (roomManager != null)
        {
            roomManager.RestoreExplorationButtons();
        }

        isBossBattle = false;
    }
}
