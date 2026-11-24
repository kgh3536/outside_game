
using System;
using System.IO;
using UnityEngine;

public static class SaveRepository
{
    private static string SavePath =>
        Path.Combine(
            Application.persistentDataPath,
            "outside_save.json"
        );

    private static string BackupPath =>
        Path.Combine(
            Application.persistentDataPath,
            "outside_save.bak"
        );

    // 저장 파일 생성
    public static bool Save(SaveDto data)
    {
        if (data == null)
            return false;

        string tempPath = SavePath + ".tmp";

        try
        {
            string json = SaveCodec.Encode(data);

            if (string.IsNullOrEmpty(json))
                return false;

            Directory.CreateDirectory(
                Application.persistentDataPath
            );

            // 임시 파일 작성
            File.WriteAllText(tempPath, json);

            // 임시 파일이 정상적으로 읽히는지 확인
            if (!SaveCodec.TryDecode(
                    File.ReadAllText(tempPath),
                    out SaveDto testData) ||
                testData.version != data.version)
            {
                Debug.LogError("임시 저장 파일 검증 실패");
                return false;
            }

            // 기존 파일을 백업한 뒤 교체
            if (File.Exists(SavePath))
            {
                File.Replace(
                    tempPath,
                    SavePath,
                    BackupPath
                );
            }
            else
            {
                File.Move(tempPath, SavePath);
            }

            Debug.Log("게임 저장 완료: " + SavePath);
            return true;
        }
        catch (Exception ex)
        {
            Debug.LogError("게임 저장 실패: " + ex.Message);
            return false;
        }
        finally
        {
            if (File.Exists(tempPath))
                File.Delete(tempPath);
        }
    }

    // 주 파일 또는 백업 파일 불러오기
    public static bool TryLoad(
        Func<SaveDto, bool> validator,
        out SaveDto data)
    {
        data = null;

        if (TryReadFile(SavePath, validator, out data))
            return true;

        if (TryReadFile(BackupPath, validator, out data))
        {
            Debug.LogWarning("백업 저장 파일로 복원합니다.");
            return true;
        }

        return false;
    }

    private static bool TryReadFile(
        string path,
        Func<SaveDto, bool> validator,
        out SaveDto data)
    {
        data = null;

        if (!File.Exists(path))
            return false;

        try
        {
            string json = File.ReadAllText(path);

            if (!SaveCodec.TryDecode(json, out SaveDto candidate))
                return false;

            if (validator == null || !validator(candidate))
                return false;

            data = candidate;
            return true;
        }
        catch (Exception ex)
        {
            Debug.LogWarning(
                "저장 파일 읽기 실패: " + ex.Message
            );
            return false;
        }
    }

    public static bool HasSaveFile()
    {
        return File.Exists(SavePath) ||
               File.Exists(BackupPath);
    }
}
