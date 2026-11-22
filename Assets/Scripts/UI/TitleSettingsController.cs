using UnityEngine;

public class TitleSettingsController : MonoBehaviour
{
    [Header("설정 패널")]
    public GameObject settingsPanel;

    public void OpenSettings()
    {
        if (settingsPanel != null)
        {
            settingsPanel.SetActive(true);
        }
    }

    public void CloseSettings()
    {
        if (settingsPanel != null)
        {
            settingsPanel.SetActive(false);
        }
    }
}
