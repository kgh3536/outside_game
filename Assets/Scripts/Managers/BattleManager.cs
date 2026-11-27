using UnityEngine;
using TMPro;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.Collections;

public class BattleManager : MonoBehaviour
{
    public PlayerStatus playerStatus;

    public TMP_Text dialogueText;

    public GameObject attackButton;
    public GameObject defendButton;
    public GameObject battleItemButton;
    public GameObject runButton;

    public GameObject enemyinfoPanel;
    public TMP_Text enemyNameText;
    public TMP_Text enemyHPText;

    [Header("일반 몬스터 설정")]
    public int enemyMaxHP = 30;
    public int enemyCurrentHP;

    public int playerAttack = 10;
    public int enemyAttack = 5;

    [Header("적 공격 데미지 변동폭")]
    [SerializeField, Range(0, 10)]
    private int enemyDamageVariance = 2;

    [Header("도망 확률 설정")]
    [SerializeField, Range(0f, 1f)]
    private float escapeFailChance = 0.4f;

    [Header("최종 보스 설정")]
    public int bossMaxHP = 60;
    public int bossAttack = 8;

    [Header("게임 오버 UI")]
    [SerializeField]
    private GameOverUI gameOverUI;

    [Header("적 이미지")]
    public Image enemyImage;
    public Sprite corruptedTreeSpiritSprite;
    public Sprite mazeGuardianSprite;

    [Header("길 잃은 망령 설정")]
    public Sprite lostWraithSprite;

    [SerializeField] private int wraithMaxHP = 25;
    [SerializeField] private int wraithAttack = 6;

    [SerializeField, Range(0f, 1f)]
    private float wraithSpawnChance = 0.5f;

    [SerializeField, Range(0f, 1f)]
    private float wraithDodgeChance = 0.25f;

    private bool isWraithBattle = false;

    [Header("적 피격 모션")]
    public float hitDuration = 0.3f;
    public float shakeAmount = 15f;

    private Coroutine enemyHitCoroutine;

    [Header("적 처치 모션")]
    public float deathDuration = 0.6f;

    private bool isBattleEnding = false;

    [Header("플레이어 피격 연출")]
    public Image damageFlashImage;

    public float damageFlashDuration = 0.25f;

    private bool isTurnProcessing = false;

    [Header("오디오")]
    public AudioManager audioManager;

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
        defendButton.SetActive(false);
        battleItemButton.SetActive(false);
        enemyinfoPanel.SetActive(false);
        restartButton.SetActive(false);

        // 게임 시작 시 적 이미지 숨김
        if (enemyImage != null)
        {
            enemyImage.gameObject.SetActive(false);
        }
    }

    public void StartBattle()
    {
        isTurnProcessing = false;

        // 이미 전투 중이거나 게임 오버라면 실행하지 않음
        if (isBattleActive || isGameOver)
            return;

        // 현재 장소가 보스 방인지 확인
        isBossBattle =
            roomManager != null &&
            roomManager.IsMazeBossRoom();

        isWraithBattle = false;

        if (isBossBattle)
        {
            currentEnemyName = "미궁의 수호자";
            currentEnemyMaxHP = bossMaxHP;
            currentEnemyAttack = bossAttack;
        }
        else if (roomManager != null &&
                 roomManager.IsMazeExploration() &&
                 Random.value < wraithSpawnChance)
        {
            // 미궁에서 망령 등장
            isWraithBattle = true;

            currentEnemyName = "길 잃은 망령";
            currentEnemyMaxHP = wraithMaxHP;
            currentEnemyAttack = wraithAttack;
        }
        else
        {
            // 기존 일반 몬스터
            currentEnemyName = "타락한 나무";
            currentEnemyMaxHP = enemyMaxHP;
            currentEnemyAttack = enemyAttack;
        }

        isBattleActive = true;
        isBattleEnding = false;

        enemyCurrentHP = currentEnemyMaxHP;

        enemyinfoPanel.SetActive(true);
        attackButton.SetActive(true);
        runButton.SetActive(true);
        defendButton.SetActive(true);
        battleItemButton.SetActive(true);

        enemyNameText.text = currentEnemyName;

        UpdateEnemyHP();

        // 현재 적 이름에 맞는 이미지 표시
        UpdateEnemyImage(currentEnemyName);

        dialogueText.text =
            "* " + currentEnemyName + "가 나타났다!";
    }

    private void UpdateEnemyImage(string enemyName)
    {
        if (enemyImage == null)
        {
            Debug.LogError("EnemyImage가 연결되지 않았습니다!");
            return;
        }

        if (enemyImage.sprite == null)
        {
            Debug.LogWarning(enemyName + "의 이미지가 연결되지 않았습니다.");
        }

        switch (enemyName)
        {
            case "타락한 나무":
                enemyImage.sprite = corruptedTreeSpiritSprite;
                break;

            case "길 잃은 망령":
                enemyImage.sprite = lostWraithSprite;
                break;

            case "미궁의 수호자":
                enemyImage.sprite = mazeGuardianSprite;
                break;

            default:
                enemyImage.sprite = null;
                break;
        }

        if (enemyImage.sprite != null)
        {
            enemyImage.color = Color.white;
            enemyImage.gameObject.SetActive(true);
        }
        else
        {
            enemyImage.gameObject.SetActive(false);
        }
    }

    private void PlayEnemyHitMotion()
    {
        if (enemyImage == null || !enemyImage.gameObject.activeInHierarchy)
            return;

        if (enemyHitCoroutine != null)
        {
            StopCoroutine(enemyHitCoroutine);
            enemyImage.rectTransform.anchoredPosition = enemyOriginalPosition;
            enemyImage.color = Color.white;
        }

        enemyHitCoroutine = StartCoroutine(EnemyHitMotion());
    }

    private Vector2 enemyOriginalPosition;

    private IEnumerator EnemyHitMotion()
    {
        RectTransform rect = enemyImage.rectTransform;

        enemyOriginalPosition = rect.anchoredPosition;
        Color originalColor = enemyImage.color;

        float elapsed = 0f;

        while (elapsed < hitDuration)
        {
            elapsed += Time.deltaTime;

            float offset = Mathf.Sin(elapsed * 70f) * shakeAmount;

            rect.anchoredPosition =
                enemyOriginalPosition + new Vector2(offset, 0f);

            enemyImage.color = Color.Lerp(
                Color.red,
                originalColor,
                elapsed / hitDuration
            );

            yield return null;
        }

        rect.anchoredPosition = enemyOriginalPosition;
        enemyImage.color = originalColor;

        enemyHitCoroutine = null;
    }


    private IEnumerator PlayerDamageFlash()
    {
        if (damageFlashImage == null)
            yield break;

        float elapsed = 0f;

        Color flashColor = Color.red;
        flashColor.a = 0f;

        while (elapsed < damageFlashDuration)
        {
            elapsed += Time.deltaTime;

            float progress = Mathf.Clamp01(
                elapsed / damageFlashDuration
            );

            // 처음에는 붉어졌다가 다시 투명해짐
            float alpha = Mathf.Sin(progress * Mathf.PI) * 0.35f;

            flashColor.a = alpha;
            damageFlashImage.color = flashColor;

            yield return null;
        }

        flashColor.a = 0f;
        damageFlashImage.color = flashColor;
    }

    private int GetRandomEnemyDamage()
    {
        int minDamage = Mathf.Max(
            1, currentEnemyAttack - enemyDamageVariance
        );

        int maxDamage = currentEnemyAttack + enemyDamageVariance;

        // 정수 Random.Range의 최댓값은 포함되지 않음
        return Random.Range(minDamage, maxDamage + 1);
    }

    private IEnumerator EnemyCounterAttack(int finalAttack)
    {
        isTurnProcessing = true;

        // 적 피격 모션 종료까지 대기
        yield return new WaitForSeconds(hitDuration);

        // 적의 랜덤 반격 데미지
        int randomDamage = GetRandomEnemyDamage();

        playerStatus.TakeDamage(randomDamage);

        // 화면 붉은 점멸
        yield return new WaitForSeconds(damageFlashDuration);

        // 플레이어 HP가 0이면 게임 오버
        if (playerStatus.currentHP <= 0)
        {
            isTurnProcessing = false;
            LoseBattle();
            yield break;
        }

        dialogueText.text =
            "* 유나가 " + finalAttack +
            "의 피해를 주었다!\n" +
            "* " + currentEnemyName + "가 " +
            randomDamage +
            "의 피해로 반격했다!";

        isTurnProcessing = false;
    }


    private IEnumerator EnemyDeathMotion()
    {
        // 마지막 피격 모션이 끝날 때까지 대기
        yield return new WaitForSeconds(hitDuration);

        if (enemyImage == null)
            yield break;

        Color originalColor = enemyImage.color;

        float elapsed = 0f;

        while (elapsed < deathDuration)
        {
            elapsed += Time.deltaTime;

            float alpha = Mathf.Lerp(
                originalColor.a,
                0f,
                Mathf.Clamp01(elapsed / deathDuration)
            );

            Color newColor = originalColor;
            newColor.a = alpha;

            enemyImage.color = newColor;

            yield return null;
        }

        // 적 이미지 숨기기
        enemyImage.gameObject.SetActive(false);

        // 다음 전투를 위해 원래 색상 복원
        enemyImage.color = originalColor;
    }

    private IEnumerator HandleBattleVictory()
    {
        isBattleEnding = true;

        // 처치 모션 중 버튼 입력 방지
        attackButton.SetActive(false);
        runButton.SetActive(false);
        defendButton.SetActive(false);
        battleItemButton.SetActive(false);

        // 현재 전투 정보 저장
        bool bossVictory = isBossBattle;
        string defeatedEnemyName = currentEnemyName;
        
        if (audioManager != null)
        {
            audioManager.PlayEnemyDeath();
        }

        // 적 처치 모션 재생
        yield return StartCoroutine(EnemyDeathMotion());

        // 경험치 지급
        int gainedExp = bossVictory ? 30 :
                isWraithBattle ? 12 : 10;

        if (playerStatus != null)
        {
            playerStatus.GainExp(gainedExp);
        }

        // 기존 전투 종료 처리
        EndBattle(
            "* " + defeatedEnemyName + "를 쓰러뜨렸다!"
        );

        // 보스 승리 시 기존 미궁 진행 처리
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

        isBattleEnding = false;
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
        if (!isBattleActive || isGameOver || isBattleEnding || isTurnProcessing)
            return;

        // 레벨에 따른 공격력 계산
        int levelBonus = (playerStatus.playerLevel - 1) * 2;
        int finalAttack = playerAttack + levelBonus;

        // 공격 전 HP 저장 (테스트용)
        int previousEnemyHP = enemyCurrentHP;

        // 길 잃은 망령의 공격 회피 판정
        if (isWraithBattle && Random.value < wraithDodgeChance)
        {
            if (audioManager != null)
                audioManager.PlaySwordSwing();

            dialogueText.text =
                "* 유나가 검을 휘둘렀다!\n" +
                "* 길 잃은 망령이 공격을 회피했다!";

            // 공격이 빗나가도 적은 반격
            StartCoroutine(EnemyCounterAttack(0));

            return;
        }

        // 실제 피해량 적용
        enemyCurrentHP = Mathf.Max(
            0, enemyCurrentHP - finalAttack
        );

        UpdateEnemyHP();

        if (audioManager != null)
        {
            audioManager.PlaySwordSwing();
            audioManager.PlayEnemyHit();
        }

        // 적 피격 모션 실행
        PlayEnemyHitMotion();

        // 적 HP가 0이면 처치 모션 실행
        if (enemyCurrentHP <= 0)
        {
            StartCoroutine(HandleBattleVictory());
            return;
        }

        // 적의 반격 및 플레이어 피격 연출
        StartCoroutine(EnemyCounterAttack(finalAttack));
    }


    public void PlayerDefend()
    {
        // 전투 중에만 방어 가능
        if (!isBattleActive || isGameOver ||
            isBattleEnding || isTurnProcessing)
            return;

        // 중복 입력 방지
        isTurnProcessing = true;

        StartCoroutine(DefendTurn());
    }

    private IEnumerator DefendTurn()
    {
        dialogueText.text = "* 유나는 방어 자세를 취했다!";

        // 적의 공격 전 잠시 대기
        yield return new WaitForSeconds(0.4f);

        int randomDamage = GetRandomEnemyDamage();

        int reducedDamage =
            Mathf.CeilToInt(randomDamage * 0.5f);

        // 플레이어에게 피해 적용
        playerStatus.TakeDamage(reducedDamage);

        // HP가 0이 되면 게임 오버
        if (playerStatus.currentHP <= 0)
        {
            isTurnProcessing = false;
            LoseBattle();
            yield break;
        }

        dialogueText.text =
            "* 유나는 공격을 방어했다!\n" +
            "* " + currentEnemyName + "의 공격으로 " +
            reducedDamage + "의 피해를 받았다.";

        isTurnProcessing = false;
    }

    public void OnItemUsed()
    {
        // 전투 중이며 행동 가능한 상태인지 확인
        if (!CanUseBattleItem)
            return;

        // 아이템을 사용한 턴은 진행 중으로 처리
        isTurnProcessing = true;

        StartCoroutine(ItemCounterAttack());
    }

    private IEnumerator ItemCounterAttack()
    {
        dialogueText.text =
            "* 유나는 반창고를 사용했다!\n" +
            "* HP를 회복했다!";

        // 반격 전 잠시 대기
        yield return new WaitForSeconds(0.4f);

        int randomDamage = GetRandomEnemyDamage();

        playerStatus.TakeDamage(randomDamage);


        if (playerStatus.currentHP <= 0)
        {
            isTurnProcessing = false;
            LoseBattle();
            yield break;
        }

        dialogueText.text =
            "* 유나는 반창고를 사용했다!\n" +
            "* " + currentEnemyName + "가 " +
            currentEnemyAttack + "의 피해로 반격했다.";

        // 여기서 다음 턴 시작
        isTurnProcessing = false;
    }

    public void CheckPlayerGameOver()
    {
        if (isGameOver || playerStatus == null)
            return;

        if (playerStatus.currentHP <= 0)
        {
            LoseBattle();
        }
    }


    void LoseBattle()
    {
        isBattleActive = false;
        isGameOver = true;
        isBossBattle = false;

        // 게임오버 음악 재생
        if (audioManager != null)
        {
            audioManager.PlayGameOverBGM();
        }

        // 전투 UI 숨기기
        attackButton.SetActive(false);
        runButton.SetActive(false);
        defendButton.SetActive(false);
        enemyinfoPanel.SetActive(false);
        battleItemButton.SetActive(false);

        // 적 이미지 숨기기
        if (enemyImage != null)
        {
            enemyImage.gameObject.SetActive(false);
        }

        // 게임 오버 메시지
        dialogueText.text =
            "* 유나는 쓰러졌다...";

        // 재시작 버튼 표시
        restartButton.SetActive(true);

        Debug.Log("게임 오버");

        if (gameOverUI != null)
        {
            gameOverUI.ShowGameOver();
        }

        if (restartButton != null)
        {
            restartButton.SetActive(false);
        }
    }

    public void RestartGame()
    {

        SceneManager.LoadScene(
            SceneManager.GetActiveScene().buildIndex
        );
    }

    public void RunAway()
    {
        if (!isBattleActive || isGameOver ||
            isBattleEnding || isTurnProcessing)
            return;

        // 보스전에서는 도망 불가
        if (isBossBattle)
        {
            dialogueText.text =
                "* 미궁의 수호자가 퇴로를 막고 있다!\n" +
                "* 이 전투에서는 도망칠 수 없다.";

            return;
        }

        // 도망 실패 판정 (40%)
        if (Random.value < escapeFailChance)
        {
            // 중복 입력 방지
            isTurnProcessing = true;

            StartCoroutine(EscapeFailure());
            return;
        }

        // 도망 성공 (60%)
        EndBattle(
            "* " + currentEnemyName + "에게서 도망쳤다!"
        );
    }

    private IEnumerator EscapeFailure()
    {
        // 도망 실패 메시지
        dialogueText.text =
            "* 도망치려고 했지만 실패했다!\n" +
            "* " + currentEnemyName + "가 공격을 준비한다!";

        // 잠시 대기
        yield return new WaitForSeconds(0.5f);

        // 적 반격 데미지
        int damage = GetRandomEnemyDamage();

        // HP 감소
        // 기존 OnDamaged 이벤트로 피격음과 점멸 효과 실행
        playerStatus.TakeDamage(damage);

        // HP가 0이면 게임 오버
        if (playerStatus.currentHP <= 0)
        {
            isTurnProcessing = false;
            LoseBattle();
            yield break;
        }

        dialogueText.text =
            "* 도망에 실패했다!\n" +
            "* " + currentEnemyName + "의 공격으로 " +
            damage + "의 피해를 입었다!";

        // 다음 턴 진행 가능
        isTurnProcessing = false;
    }

    void EndBattle(string message)
    {
        isBattleActive = false;

        attackButton.SetActive(false);
        runButton.SetActive(false);
        defendButton.SetActive(false);
        battleItemButton.SetActive(false);

        dialogueText.text = message;

        enemyinfoPanel.SetActive(false);

        if (enemyImage != null)
        {
            enemyImage.gameObject.SetActive(false);
        }

        // 전투 종료 후 탐험 버튼 복구
        if (roomManager != null)
        {
            roomManager.RestoreExplorationButtons();
        }

        isBossBattle = false;
    }

    public bool CanUseBattleItem
    {
        get
        {
            return isBattleActive &&
                   !isGameOver &&
                   !isBattleEnding &&
                   !isTurnProcessing;
        }
    }

    private void OnEnable()
    {
        if (playerStatus != null)
        {
            playerStatus.OnDamaged += HandlePlayerDamaged;
        }
    }

    private void OnDisable()
    {
        if (playerStatus != null)
        {
            playerStatus.OnDamaged -= HandlePlayerDamaged;
        }
    }


    private Coroutine playerDamageCoroutine;

    private void HandlePlayerDamaged(int damage)
    {
        if (damageFlashImage != null)
        {
            // 이전 피격 효과가 실행 중이면 중지
            if (playerDamageCoroutine != null)
            {
                StopCoroutine(playerDamageCoroutine);
            }

            // 새로운 피격 효과 실행
            playerDamageCoroutine =
                StartCoroutine(PlayerDamageFlash());
        }

        // 피해 효과음
        if (audioManager != null)
        {
            audioManager.PlayPlayerHit();
        }
    }
}
