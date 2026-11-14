using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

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

        if(dialoguePanelImage != null)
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
}
