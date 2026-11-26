using UnityEngine;

/// <summary>코드 수정 없이 숲의 단검 발견 확률과 최대 탐험 횟수를 조정합니다.</summary>
[CreateAssetMenu(fileName = "ForestBalanceData", menuName = "OUTSIDE/Forest Balance Data")]
public class ForestBalanceData : ScriptableObject
{
    [Range(0f, 1f)] public float daggerBonusChance = 0.08f;
    [Min(1)] public int guaranteedDaggerStep = 8;
}
