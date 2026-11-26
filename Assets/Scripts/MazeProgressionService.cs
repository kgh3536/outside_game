using UnityEngine;

/// <summary>미궁의 이동 횟수와 데이터에 따라 다음 진행 단계를 판정하는 독립 서비스.</summary>
public static class MazeProgressionService
{
    public static bool ShouldEnterBoss(int moveCount, int defaultBossMoveCount, OutsideProgressionData data)
    {
        int required = data != null ? Mathf.Max(1, data.mazeBossStartCount) : defaultBossMoveCount;
        return moveCount >= required;
    }

    public static bool ShouldShowWarning(int moveCount, int defaultBossMoveCount, OutsideProgressionData data)
    {
        int required = data != null ? Mathf.Max(1, data.mazeBossStartCount) : defaultBossMoveCount;
        int warningGap = data != null ? Mathf.Max(0, data.mazeWarningBeforeBoss) : 3;
        return warningGap > 0 && moveCount == required - warningGap;
    }

    public static int GetBossStartCount(int defaultBossMoveCount, OutsideProgressionData data)
    {
        return data != null ? Mathf.Max(1, data.mazeBossStartCount) : defaultBossMoveCount;
    }
}
