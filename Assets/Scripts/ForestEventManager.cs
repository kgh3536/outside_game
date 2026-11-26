using UnityEngine;

/// <summary>
/// 숲 탐험 인카운터 판정 담당. 화면·스토리·저장 상태는 RoomManager가 관리합니다.
/// </summary>
public class ForestEventManager : MonoBehaviour
{
    [Header("숲 밸런스 데이터 (미연결 시 RoomManager 기존 값 사용)")]
    [SerializeField] private ForestBalanceData balanceData;

    public EncounterManager.EncounterType SelectDeepForestEncounter(
        EncounterManager encounterManager,
        int steps,
        float fallbackBonusChance,
        int fallbackGuaranteedStep)
    {
        if (encounterManager == null)
        {
            Debug.LogWarning("ForestEventManager: EncounterManager가 연결되지 않았습니다.");
            return EncounterManager.EncounterType.None;
        }

        int guaranteedStep = balanceData != null
            ? Mathf.Max(1, balanceData.guaranteedDaggerStep)
            : Mathf.Max(1, fallbackGuaranteedStep);
        float bonusChance = balanceData != null
            ? Mathf.Clamp01(balanceData.daggerBonusChance)
            : Mathf.Clamp01(fallbackBonusChance);

        EncounterManager.EncounterType encounter = encounterManager.CheckEncounter();

        if (steps >= guaranteedStep)
            return EncounterManager.EncounterType.Item;

        if (encounter != EncounterManager.EncounterType.Item &&
            Random.value < bonusChance)
            return EncounterManager.EncounterType.Item;

        return encounter;
    }
}
