using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class RoomUILayoutController : MonoBehaviour
{
    // 이동 및 조사 버튼
    public RectTransform leftButton;
    public RectTransform frontButton;
    public RectTransform rightButton;
    public RectTransform backButton;
    public RectTransform houseInspectButton;
    public RectTransform inventoryButton;

    // 캐릭터 UI
    public RectTransform statusPanel;
    public RectTransform characterImage;

    // 대사창
    public Image dialoguePanelImage;

    // 숲의 기존 배치 보관
    private readonly Dictionary<RectTransform, LayoutState>
        forestLayouts = new Dictionary<RectTransform, LayoutState>();

    private Color originalDialogueColor;

    // 버튼을 여러 장소에서 재사용하므로 최초 기본 문구를 기억한다.
    private string originalFrontButtonLabel;
    private string originalRightButtonLabel;

    private static string ReadButtonLabel(RectTransform button)
    {
        if (button == null) return null;
        TMP_Text label = button.GetComponentInChildren<TMP_Text>(true);
        return label != null ? label.text : null;
    }

    private static void SetButtonLabel(RectTransform button, string value)
    {
        if (button == null || value == null) return;
        TMP_Text label = button.GetComponentInChildren<TMP_Text>(true);
        if (label != null) label.text = value;
    }

    private void ResetDirectionButtonLabels()
    {
        SetButtonLabel(frontButton, originalFrontButtonLabel);
        SetButtonLabel(rightButton, "오른쪽으로");
    }


    // 공통 조사 버튼
    public RectTransform mansionInspectButton;

    // 장소별 조사 버튼 위치
    public Vector2 livingRoomInspectPos = new Vector2(0f, -100f);
    public Vector2 studyInspectPos = new Vector2(0f, -100f);
    public Vector2 bathroomInspectPos = new Vector2(0f, -100f);

    private struct LayoutState
    {
        public Vector2 anchorMin;
        public Vector2 anchorMax;
        public Vector2 pivot;
        public Vector2 anchoredPosition;
        public Vector2 sizeDelta;
        public Vector3 localScale;

        public LayoutState(RectTransform rect)
        {
            anchorMin = rect.anchorMin;
            anchorMax = rect.anchorMax;
            pivot = rect.pivot;
            anchoredPosition = rect.anchoredPosition;
            sizeDelta = rect.sizeDelta;
            localScale = rect.localScale;
        }

        public void Restore(RectTransform rect)
        {
            rect.anchorMin = anchorMin;
            rect.anchorMax = anchorMax;
            rect.pivot = pivot;
            rect.anchoredPosition = anchoredPosition;
            rect.sizeDelta = sizeDelta;
            rect.localScale = localScale;
        }
    }

    private void Awake()
    {
        // 게임 시작 시 원래 숲 UI 위치 저장
        SaveLayout(leftButton);
        SaveLayout(frontButton);
        SaveLayout(rightButton);
        SaveLayout(backButton);
        SaveLayout(houseInspectButton);
        SaveLayout(inventoryButton);
        SaveLayout(statusPanel);
        SaveLayout(characterImage);

        originalFrontButtonLabel = ReadButtonLabel(frontButton);
        originalRightButtonLabel = ReadButtonLabel(rightButton);

        if (dialoguePanelImage != null)
        {
            originalDialogueColor = dialoguePanelImage.color;
        }
    }

    private void SaveLayout(RectTransform rect)
    {
        if (rect != null && !forestLayouts.ContainsKey(rect))
            forestLayouts.Add(rect, new LayoutState(rect));
    }

    // 장소에 따라 UI 배치 변경
    public void ApplyLayout(bool isMansion)
    {
        // 먼저 이전 장소의 버튼 문구를 초기화한다.
        // RoomManager.ShowRoom()에서 2층 계단참 방문 기록은
        // ShowChoicesFromData() 이후 다시 적용된다.
        ResetDirectionButtonLabels();

        if (!isMansion)
        {
            // 기존 숲 UI 배치 복구
            foreach (var item in forestLayouts)
                item.Value.Restore(item.Key);

            if (dialoguePanelImage != null)
                dialoguePanelImage.color = originalDialogueColor;

            return;
        }

        // 저택 전용 UI 배치
        // Anchor X, Y
        // Pivot X, Y
        // Pos X, Y
        // Width, Height


        // 상태창: 왼쪽 상단
        SetPosition(statusPanel,
            0f, 1f, 0f, 1f,
            40f, -35f, 420f, 150f);

        // 유나 캐릭터: 왼쪽 하단
        SetPosition(characterImage,
            0f, 0f, 0f, 0f,
            45f, 215f, 220f, 430f);


        // 방향 버튼: 화면 중앙 좌우
        SetPosition(leftButton,
            0.30f, 0.58f, 0.5f, 0.5f,
            0f, 0f, 240f, 56f);

        SetPosition(frontButton,
            0.50f, 0.58f, 0.5f, 0.5f,
            0f, 0f, 240f, 56f);

        SetPosition(rightButton,
            0.70f, 0.58f, 0.5f, 0.5f,
            0f, 0f, 240f, 56f);

        // 하단 기능 버튼
        SetPosition(backButton,
            0.30f, 0.23f, 0.5f, 0.5f,
            0f, 0f, 180f, 52f);


        SetPosition(houseInspectButton,
            0.57f, 0.23f, 0.5f, 0.5f,
            0f, 0f, 180f, 52f);


        SetPosition(inventoryButton,
            0.84f, 0.23f, 0.5f, 0.5f,
            0f, 0f, 150f, 52f);

        // 저택에서만 어두운 대사창 사용
        if (dialoguePanelImage != null)
        {
            dialoguePanelImage.color =
                new Color32(25, 36, 49, 220);
        }

    }



    public void ApplyLivingRoomLayout()
    {
        // 1. 사진 조사 / 테이블 조사
        // 두 조사에 동일한 HouseInspectButton 사용
        SetPosition(houseInspectButton,
            0.46f, 0.42f,
            0.5f, 0.5f,
            0f, 0f,
            160f, 48f);

        // 2. 앞으로: 2층 계단
        SetPosition(frontButton,
            0.61f, 0.36f,
            0.5f, 0.5f,
            0f, 0f,
            160f, 48f);

        // 3. 오른쪽: 1층 복도
        SetPosition(rightButton,
            0.82f, 0.53f,
            0.5f, 0.5f,
            0f, 0f,
            180f, 48f);

        // 4. 뒤로가기: 왼쪽 아래
        SetPosition(backButton,
            0.28f, 0.25f,
            0.5f, 0.5f,
            0f, 0f,
            150f, 46f);

        // 위치 적용 확인용 로그
        if (houseInspectButton != null)
        {
            Debug.Log(
                "[거실 조사 버튼] 위치: " +
                houseInspectButton.anchoredPosition +
                " / Anchor: " +
                houseInspectButton.anchorMin
            );
        }
    }

    public void UpdateLivingRoomInspectPosition(bool isPhotoInspect)
    {
        if (houseInspectButton == null)
            return;

        if (isPhotoInspect)
        {
            // 사진 조사: 장식장 앞
            SetPosition(houseInspectButton,
                0.46f, 0.6f,
                0.5f, 0.5f,
                0f, 0f,
                160f, 48f);
        }
        else
        {
            // 테이블 조사: 테이블 위
            SetPosition(houseInspectButton,
                0.35f, 0.29f,
                0.5f, 0.5f,
                0f, 0f,
                160f, 48f);
        }
    }


    // 저택 1층 복도 전용 버튼 배치
    public void ApplyHallwayLayout()
    {
        // 왼쪽: 저택 출구
        SetPosition(leftButton,
            0.30f, 0.48f,
            0.5f, 0.5f,
            0f, 0f,
            180f, 50f);

        // 오른쪽: 발전기실 문
        SetPosition(rightButton,
            0.76f, 0.48f,
            0.5f, 0.5f,
            0f, 0f,
            180f, 50f);

        // 뒤로가기: 저택 거실
        SetPosition(backButton,
            0.30f, 0.23f,
            0.5f, 0.5f,
            0f, 0f,
            160f, 48f);
    }

    public void ApplyUpstairsLandingLayout()
    {
        // 중앙 문: 서재로 이동
        SetPosition(frontButton,
            0.54f, 0.48f,
            0.5f, 0.5f,
            0f, 0f,
            180f, 50f);

        // 오른쪽 문: 화장실로 이동
        SetPosition(rightButton,
            0.88f, 0.48f,
            0.5f, 0.5f,
            0f, 0f,
            180f, 50f);

        // 왼쪽 계단: 1층으로 이동
        SetPosition(backButton,
            0.30f, 0.22f,
            0.5f, 0.5f,
            0f, 0f,
            150f, 48f);
    }

    public void ApplyStudyLayout()
    {
        // 책상 조사: 실제 책상 위에 배치
        SetPosition(mansionInspectButton,
            0.33f, 0.34f,
            0.5f, 0.5f,
            0f, 0f,
            160f, 48f);

        // 뒤로가기: 오른쪽 출입문 근처
        SetPosition(backButton,
            0.83f, 0.37f,
            0.5f, 0.5f,
            0f, 0f,
            160f, 48f);
    }


    public void ApplyBathroomLayout()
    {
        // 수납장 조사: 중앙 수납장 근처
        SetPosition(mansionInspectButton,
            0.48f, 0.43f,
            0.5f, 0.5f,
            0f, 0f,
            150f, 46f);

        // 뒤로가기: 오른쪽 하단
        SetPosition(backButton,
            0.80f, 0.31f,
            0.5f, 0.5f,
            0f, 0f,
            150f, 46f);
    }


    public void UpdateUpstairsLandingLabels(
        bool studyVisited,
        bool bathroomVisited)
    {
        // 중앙 문
        if (frontButton != null)
        {
            TMPro.TMP_Text frontText =
                frontButton.GetComponentInChildren<TMPro.TMP_Text>(true);

            if (frontText != null)
            {
                // 중앙 문은 서재로 연결됨: 방문 전 ???, 방문 후 서재
                frontText.text = studyVisited ? "서재" : "???";
            }
        }

        // 오른쪽 문
        if (rightButton != null)
        {
            TMPro.TMP_Text rightText =
                rightButton.GetComponentInChildren<TMPro.TMP_Text>(true);

            if (rightText != null)
            {
                // 오른쪽 문은 화장실로 연결됨: 방문 전 ???, 방문 후 화장실
                rightText.text = bathroomVisited ? "화장실" : "???";
            }
        }

        // 왼쪽 계단
        if (backButton != null)
        {
            TMPro.TMP_Text backText =
                backButton.GetComponentInChildren<TMPro.TMP_Text>(true);

            if (backText != null)
                backText.text = "1층으로";
        }
    }


    public void UpdateLivingRoomFrontLabel()
    {
        if (frontButton == null)
            return;

        TMPro.TMP_Text buttonText =
            frontButton.GetComponentInChildren<TMPro.TMP_Text>(true);

        if (buttonText != null)
        {
            buttonText.text = "2층으로";
        }
    }

    private void SetPosition(
        RectTransform rect,
        float anchorX, float anchorY,
        float pivotX, float pivotY,
        float posX, float posY,
        float width, float height)
    {
        if (rect == null)
            return;

        rect.anchorMin = new Vector2(anchorX, anchorY);
        rect.anchorMax = new Vector2(anchorX, anchorY);
        rect.pivot = new Vector2(pivotX, pivotY);
        rect.anchoredPosition = new Vector2(posX, posY);
        rect.sizeDelta = new Vector2(width, height);
        rect.localScale = Vector3.one;
    }

    public void ApplyInspectPosition(Vector2 position)
    {
        if (mansionInspectButton == null)
            return;

        // 모든 장소에서 동일한 앵커 기준 사용
        mansionInspectButton.anchorMin =
            new Vector2(0.5f, 0.5f);

        mansionInspectButton.anchorMax =
            new Vector2(0.5f, 0.5f);

        mansionInspectButton.pivot =
            new Vector2(0.5f, 0.5f);

        // Inspector에 저장된 위치 적용
        mansionInspectButton.anchoredPosition = position;
    }

    // 뒤로가기 버튼 문구 초기화
    public void ResetBackButtonLabel()
    {
        if (backButton == null)
            return;

        TMPro.TMP_Text backText =
            backButton.GetComponentInChildren<TMPro.TMP_Text>(true);

        if (backText != null)
        {
            backText.text = "뒤로가기";
        }
    }

}
