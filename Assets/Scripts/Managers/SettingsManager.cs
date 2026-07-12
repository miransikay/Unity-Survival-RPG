using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using static SaveManager;

public class SettingsManager : MonoBehaviour
{
    public static SettingsManager Instance { get; set; }

    public Button backBTN;

    public Slider masterSlider;
    public GameObject masterValue;

    public Slider musicSlider;
    public GameObject musicValue;

    public Slider effectsSlider;
    public GameObject effectsValue;

    private void Start()
    {
        backBTN.onClick.AddListener(() =>
        {
            SaveManager.Instance.SaveVolumeSettings(musicSlider.value,effectsSlider.value,masterSlider.value);

            print("Saved to Player Pref");
        });

        masterSlider.onValueChanged.AddListener((value) =>
        {
            if (SoundManager.Instance != null)
            {
                SoundManager.Instance.ChangeMasterVolume(value / masterSlider.maxValue);
            }
        });

        musicSlider.onValueChanged.AddListener((value) =>
        {
            if (SoundManager.Instance != null)
            {
                SoundManager.Instance.ChangeMusicVolume(value / musicSlider.maxValue);
            }
        });

        effectsSlider.onValueChanged.AddListener((value) =>
        {
            if (SoundManager.Instance != null)
            {
                SoundManager.Instance.ChangeEffectsVolume(value / effectsSlider.maxValue);
            }
        });

        StartCoroutine(LoadAndApplySettings());
    }

    private IEnumerator LoadAndApplySettings()
    {
        LoadAndSetVolume();

        // Load GraphicsSettings
        // Load Key Bindings

        yield return new WaitForSeconds(0.1f);
    }

    private void LoadAndSetVolume()
    {
        if (SaveManager.Instance == null) return;

        SaveManager.VolumeSettings volumeSettings = SaveManager.Instance.LoadVolumeSettings();

        if (volumeSettings == null) return;

        masterSlider.value = volumeSettings.master;
        musicSlider.value = volumeSettings.music;
        effectsSlider.value = volumeSettings.effects;

        if (SoundManager.Instance != null)
        {
            SoundManager.Instance.ChangeMasterVolume(volumeSettings.master / masterSlider.maxValue);
            SoundManager.Instance.ChangeMusicVolume(volumeSettings.music / musicSlider.maxValue);
            SoundManager.Instance.ChangeEffectsVolume(volumeSettings.effects / effectsSlider.maxValue);
        }

        print("Volume Settings are Loaded");
    }

    private void Awake()
    {
        
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
        }
        else
        {
            Instance = this;
            
        }
    }

    private void Update()
    {
        masterValue.GetComponent<TextMeshProUGUI>().text = "" + (masterSlider.value) + "";
        musicValue.GetComponent<TextMeshProUGUI>().text = "" + (musicSlider.value) + "";
        effectsValue.GetComponent<TextMeshProUGUI>().text = "" + (effectsSlider.value) + "";
    }
}
