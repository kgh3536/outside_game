
using UnityEngine;

public static class SaveCodec
{
    // DTO를 JSON 문자열로 변환
    public static string Encode(SaveDto data)
    {
        if (data == null)
            return null;

        return JsonUtility.ToJson(data, true);
    }

    // JSON 문자열을 DTO로 변환
    public static bool TryDecode(
        string json,
        out SaveDto data)
    {
        data = null;

        if (string.IsNullOrWhiteSpace(json))
            return false;

        try
        {
            data = JsonUtility.FromJson<SaveDto>(json);
            return data != null;
        }
        catch (System.Exception ex)
        {
            Debug.LogWarning("JSON 변환 실패: " + ex.Message);
            data = null;
            return false;
        }
    }
}
