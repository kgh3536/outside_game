using UnityEngine;
using System.Collections;
using TMPro;

public class SaveManager : MonoBehaviour
{
    [Header("게임 시스템")]
    public PlayerStatus playerStatus;
    public InventoryManager inventoryManager;
    public RoomManager roomManager;
    public BattleManager battleManager;

    [Header("게임 메뉴")]
    public GameMenuController gameMenuController;

    [Header("저장 및 불러오기 결과 표시")]
    [SerializeField] private TMP_Text saveStatusText;
    [SerializeField, Min(0.1f)] private float statusDuration = 2.5f;
    private Coroutine statusCoroutine;

    private void ShowSaveStatus(string message)
    {
        if (saveStatusText == null)
        {
            Debug.LogWarning("Save Status Text가 연결되지 않았습니다.");
            return;
        }

        if (statusCoroutine != null)
            StopCoroutine(statusCoroutine);

        saveStatusText.text = message;
        statusCoroutine = StartCoroutine(ClearSaveStatus());
    }

    private IEnumerator ClearSaveStatus()
    {
        // 게임 메뉴에서 Time.timeScale이 0이어도 정상적으로 동작한다.
        yield return new WaitForSecondsRealtime(statusDuration);
        if (saveStatusText != null)
            saveStatusText.text = string.Empty;
        statusCoroutine = null;
    }

    // 저장 버튼에서 호출
    public void SaveGame()
    {
        if (playerStatus == null ||
            inventoryManager == null ||
            roomManager == null)
        {
            Debug.LogError("SaveManager 참조가 누락되었습니다.");
            ShowSaveStatus("저장 실패: 게임 시스템을 확인해 주세요.");
            return;
        }

        if (!roomManager.CanSaveGame())
        {
            Debug.LogWarning("현재 장소 또는 이벤트에서는 저장할 수 없습니다.");
            ShowSaveStatus("현재 장소 또는 이벤트에서는 저장할 수 없습니다.");
            return;
        }

        // 실행 상태를 DTO로 복사
        SaveDto data = SaveMapper.Capture(
            playerStatus,
            inventoryManager,
            roomManager
        );

        Debug.Log("[SAVE] 저장할 장소: " + data.roomID);

        // 생성한 데이터 검증
        if (!ValidateSave(data))
        {
            Debug.LogError("저장 데이터 검증 실패");
            ShowSaveStatus("저장 실패: 저장 데이터가 올바르지 않습니다.");
            return;
        }

        // JSON 파일 저장 결과가 성공일 때만 완료 표시
        if (SaveRepository.Save(data))
        {
            Debug.Log("OUTSIDE 저장 성공!");
            ShowSaveStatus("게임이 저장되었습니다.");
        }
        else
        {
            ShowSaveStatus("게임 저장에 실패했습니다.");
        }
    }

    // 불러오기 버튼에서 호출
    public void LoadGame()
    {
        if (playerStatus == null ||
            inventoryManager == null ||
            roomManager == null)
        {
            Debug.LogError("SaveManager 참조가 누락되었습니다.");
            ShowSaveStatus("불러오기 실패: 게임 시스템을 확인해 주세요.");
            return;
        }

        if (battleManager != null &&
            (battleManager.isBattleActive || battleManager.isGameOver))
        {
            Debug.LogWarning("전투 중에는 불러올 수 없습니다.");
            ShowSaveStatus("현재 상태에서는 불러올 수 없습니다.");
            return;
        }

        // 진행 중인 이벤트를 덮어쓰지 않도록 검사
        if (!roomManager.CanSaveGame())
        {
            Debug.LogWarning("현재 위치에서는 불러올 수 없습니다.");
            ShowSaveStatus("현재 위치에서는 불러올 수 없습니다.");
            return;
        }

        // 주 파일 또는 백업 파일 읽기 및 검증
        if (!SaveRepository.TryLoad(ValidateSave, out SaveDto data))
        {
            Debug.LogWarning("불러올 수 있는 정상 저장 파일이 없습니다.");
            ShowSaveStatus("불러올 수 있는 저장 파일이 없습니다.");
            return;
        }

        // 게임 메뉴의 일시정지 상태 먼저 해제
        if (gameMenuController != null && gameMenuController.IsMenuOpen)
        {
            gameMenuController.CloseMenu();
        }

        // 장소와 진행 상태 복원
        if (!roomManager.RestoreRoomState(data))
        {
            Debug.LogError("장소 복원 실패");
            ShowSaveStatus("불러오기 실패: 장소를 복원할 수 없습니다.");
            return;
        }

        Debug.Log("[LOAD] 장소 복원 성공");
        // HP, 레벨, 인벤토리 복원
        SaveMapper.RestorePlayerAndInventory(
            data,
            playerStatus,
            inventoryManager
        );

        Debug.Log("OUTSIDE 불러오기 성공!");
        Debug.Log("[LOAD] 파일에 기록된 장소: " + data.roomID);
        ShowSaveStatus("로드 완료.");
    }

    // 저장 데이터 사전 검증
    private bool ValidateSave(SaveDto data)
    {
        if (!SaveMapper.ValidateBasicData(data, playerStatus))
            return false;
        if (!roomManager.CanRestoreSavedRoom(data.roomID))
            return false;
        return true;
    }

    // 타이틀에서 Continue를 눌렀는지 기록
    private static bool continueRequested = false;

    public static void RequestContinue()
    {
        continueRequested = true;
    }

    private void Start()
    {
        if (saveStatusText != null)
            saveStatusText.text = string.Empty;

        if (continueRequested)
        {
            continueRequested = false;
            StartCoroutine(LoadContinueGame());
        }
    }

    private IEnumerator LoadContinueGame()
    {
        // 게임 씬의 다른 Start() 초기화가 끝나도록 대기
        yield return null;
        LoadGame();
    }
}
