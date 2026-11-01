using UnityEngine;

public class EncounterManager : MonoBehaviour
{
    [Range(0f, 1f)]
    public float encounterChance = 0.3f;

    // 인카운터 유형
    public enum EncounterType
    {
        None,
        Item,
        Trap,
        Enemy
    }

    // 랜덤 이벤트 발생 여부 확인
    public EncounterType CheckEncounter()
    {
        float randomValue = Random.value;

        // 이벤트가 발생하지 않은 경우
        if (randomValue >= encounterChance)
        {
            Debug.Log("이벤트 없이 이동");
            return EncounterType.None;
        }

        int randomEvent = Random.Range(0, 3);

        switch (randomEvent)
        {
            case 0:
                Debug.Log("아이템 발견!");
                return EncounterType.Item;

            case 1:
                Debug.Log("함정 발견!");
                return EncounterType.Trap;

            case 2:
                Debug.Log("적 조우!");
                return EncounterType.Enemy;
        }

        return EncounterType.None;
    }
}
