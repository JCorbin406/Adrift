using UnityEngine;
using UnityEngine.UI;
using TMPro;


public class SettingsMenu : MonoBehaviour
{
    public Slider volumeSlider;
    public Slider difficultySlider;
    public Slider vertSlider;
    public Slider horizSlider;
    public Toggle godModeToggle;

    void Start()
    {
        volumeSlider.value = GameManager.Instance.GlobalVolume;
        difficultySlider.value = GameManager.Instance.difficulty;
        vertSlider.value = GameManager.Instance.vertSens;
        horizSlider.value = GameManager.Instance.horizSens;
        godModeToggle.isOn = GameManager.Instance.godMode;
    }


    public void OnVolumeChanged(float value)
    {
        GameManager.Instance.GlobalVolume = value;
    }

    public void OnDifficultyChanged(float value)
    {
        if (GameManager.Instance == null)
        {
            Debug.LogWarning("GameManager not ready yet.");
            return;
        }

        GameManager.Instance.difficulty = value;
    }



    public void OnGodModeToggled(bool isOn)
    {
        GameManager.Instance.godMode = isOn;
    }

    public void OnVerticalSensitivityChanged(float value)
    {
        GameManager.Instance.vertSens = value;
    }

    public void OnHorizontalSensitivityChanged(float value)
    {
        GameManager.Instance.horizSens = value;
    }
}
