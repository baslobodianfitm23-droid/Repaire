using UnityEngine;
using UnityEngine.UI;
public class SettingsPanelController : MonoBehaviour
{
    [Header("Panels")]
    public GameObject settingsPanel;   
    [Header("UI Elements")]
    public Slider musicSlider;         
    public Text volumeValueText;       
    void Start()
    {
        if (settingsPanel != null)
            settingsPanel.SetActive(false);
        if (musicSlider != null && AudioManager.Instance != null)
        {
            musicSlider.minValue = 0f;
            musicSlider.maxValue = 1f;
            musicSlider.value = AudioManager.Instance.GetVolume();
            musicSlider.onValueChanged.AddListener(OnSliderChanged);
            UpdateVolumeText(musicSlider.value);
        }
    }
    public void OpenSettings()
    {
        if (settingsPanel != null)
            settingsPanel.SetActive(true);
    }
    public void CloseSettings()
    {
        if (settingsPanel != null)
            settingsPanel.SetActive(false);
        PlayerPrefs.Save();
    }
    void OnSliderChanged(float value)
    {
        if (AudioManager.Instance != null)
            AudioManager.Instance.SetVolume(value);
        UpdateVolumeText(value);
    }
    void UpdateVolumeText(float value)
    {
        if (volumeValueText != null)
            volumeValueText.text = Mathf.RoundToInt(value * 100) + "%";
    }
}