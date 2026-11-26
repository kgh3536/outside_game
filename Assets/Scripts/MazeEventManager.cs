using UnityEngine;

/// <summary>
/// 미궁의 휴식 공간 및 보물상자 등장 규칙을 담당합니다.
/// 이미지/대사/보상 및 기존 진행 상태는 현재 RoomManager가 유지하며,
/// 단계적으로 역할을 분리하기 위한 첫 번째 안전한 전환 단계입니다.
/// </summary>
public class MazeEventManager : MonoBehaviour
{
    // 기존 RoomManager의 임계값(휴식: 5턴 후, 재등장 8턴 제한)을 그대로 유지
    public bool CanStartRest(bool inMaze, bool eventActive, int moveCount,
        int lastRestMove, float chance, bool hasBackground)
    {
        if (!inMaze || eventActive || moveCount < 5 || !hasBackground)
            return false;

        if (moveCount - lastRestMove <= 8)
            return false;

        return Random.value < Mathf.Clamp01(chance);
    }

    // 기존 RoomManager의 임계값(보물: 3턴 후, 재등장 6턴 제한)을 그대로 유지
    public bool CanStartTreasure(bool inMaze, bool eventActive, int moveCount,
        int lastTreasureMove, float chance, bool dependenciesReady)
    {
        if (!inMaze || eventActive || moveCount < 3 || !dependenciesReady)
            return false;

        if (moveCount - lastTreasureMove <= 6)
            return false;

        return Random.value < Mathf.Clamp01(chance);
    }
}
