
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;
using TMPro;

public class MenuAudioSettings : MonoBehaviour
{
    [Header("Audio Mixer")]
    public AudioMixer mixer;

    [Header("Menu Panels")]
    public GameObject mainMenuContent;
    public GameObject settingsPanel;

    [Header("Sound Controls")]
    public Slider musicSlider;
    public Slider sfxSlider;
    public Toggle muteToggle;

    void Start()
    {
        SaveData data = SaveSystem.Load();

        musicSlider.SetValueWithoutNotify(data.musicVolume);
        sfxSlider.SetValueWithoutNotify(data.sfxVolume);
        muteToggle.SetIsOnWithoutNotify(data.muteAll);

        musicSlider.onValueChanged.AddListener(OnVolumeChanged);
        sfxSlider.onValueChanged.AddListener(OnVolumeChanged);
        muteToggle.onValueChanged.AddListener(OnMuteChanged);

        ApplyVolume();
        AddLanguageButton();

        mainMenuContent.SetActive(true);
        settingsPanel.SetActive(false);
    }

    private void AddLanguageButton()
    {
        Button back = settingsPanel.transform.Find("BackButton").GetComponent<Button>();
        Button language = Instantiate(back, back.transform.parent);
        language.name = "LanguageButton";
        language.onClick = new Button.ButtonClickedEvent();

        RectTransform backRect = (RectTransform)back.transform;
        RectTransform languageRect = (RectTransform)language.transform;
        backRect.anchoredPosition += Vector2.left * 150f;
        backRect.sizeDelta = new Vector2(220f, backRect.sizeDelta.y);
        languageRect.anchoredPosition += Vector2.right * 130f;
        languageRect.sizeDelta = new Vector2(290f, languageRect.sizeDelta.y);

        TMP_Text label = language.GetComponentInChildren<TMP_Text>(true);
        label.text = GameLanguage.SelectionLabel;
        language.onClick.AddListener(() =>
        {
            GameLanguage.SelectNext();
            label.text = GameLanguage.SelectionLabel;
        });
    }

    void OnVolumeChanged(float value)
    {
        ApplyVolume();
        SaveSettings();
    }

    void OnMuteChanged(bool value)
    {
        ApplyVolume();
        SaveSettings();
    }

    void ApplyVolume()
    {
        ApplyVolume(mixer, musicSlider.value, sfxSlider.value, muteToggle.isOn);
    }

    internal static void ApplyVolume(AudioMixer mixer, float music, float sfx, bool mute)
    {
        mixer.SetFloat("MusicVolume", ToDecibels(mute ? 0f : music));
        mixer.SetFloat("SFXVolume", ToDecibels(mute ? 0f : sfx));
    }

    private static float ToDecibels(float volume)
    {
        return volume <= 0.001f ? -80f : Mathf.Log10(volume) * 20f;
    }

    void SaveSettings()
    {
        SaveData data = SaveSystem.Load();

        data.musicVolume = musicSlider.value;
        data.sfxVolume = sfxSlider.value;
        data.muteAll = muteToggle.isOn;

        SaveSystem.Save(data);
    }

    public void OpenSettings()
    {
        mainMenuContent.SetActive(false);
        settingsPanel.SetActive(true);
    }

    public void CloseSettings()
    {
        SaveSettings();

        settingsPanel.SetActive(false);
        mainMenuContent.SetActive(true);
    }
}
