using System;

using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class SettingsHandler : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField] private GameObject main_panel;
    [SerializeField] private LoadingScreenCore lsc;
    [SerializeField] private UpdateHandler update_handler;
    static SettingsHandler instance;
    public bool can_scare = true;
    bool is_open;

    [Header("Component References")]
    [SerializeField] private AudioMixer mixer;
    [SerializeField] private Slider sfx_slider; // Controls the sound effects volume
    [SerializeField] private Slider music_slider; // Controls the music volume

    void Start()
    {
        DDOL();

        sfx_slider.onValueChanged.AddListener(delegate {UpdateVolume("SFXVolume", sfx_slider.value); });
        music_slider.onValueChanged.AddListener(delegate {UpdateVolume("MusicVolume", music_slider.value); });

        bool first_save = PlayerPrefs.GetInt("Loaded") == 0;

        if (!first_save)
        {
            float sfx_vol = PlayerPrefs.GetFloat("SFXVolume");
            float music_vol = PlayerPrefs.GetFloat("MusicVolume");

            sfx_slider.value = sfx_vol;
            music_slider.value = music_vol;
        }
        else
        {
            PlayerPrefs.SetInt("Loaded", 1);
            PlayerPrefs.SetFloat("SFXVolume", 70);
            PlayerPrefs.SetFloat("MusicVolume", 0);
        }

        UpdateVolume("SFXVolume", sfx_slider.value);
        UpdateVolume("MusicVolume", music_slider.value);

        update_handler.RegisterUpdate(Updates);
    }

    void Updates()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {

            if (main_panel.activeSelf)
            {
                CloseSettings();
            }
            else
            {
                OpenSettings();
            }
        }
    }

    void DDOL()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
        }
        else
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
    }

    public void ChangeSuperScary()
    {
        can_scare = !can_scare;
    }

    public void ToMainMenu()
    {
        try
        {
            lsc.LoadScene("IntroScene");
        }
        catch (Exception)
        {
            GameObject.FindAnyObjectByType<LoadingScreenCore>().LoadScene("IntroScene");
        }

        CloseSettings();
    }

    public void RestartLevel()
    {
         try
        {
            lsc.LoadScene(SceneManager.GetActiveScene().name);
        }
        catch (Exception)
        {
            GameObject.FindAnyObjectByType<LoadingScreenCore>().LoadScene(SceneManager.GetActiveScene().name);
        }

        CloseSettings();
    }

    void UpdateVolume(string volume_name, float new_value)
    {
        mixer.SetFloat(volume_name, new_value);
        PlayerPrefs.SetFloat(volume_name, new_value);
    }

    public void CloseSettings()
    {
        main_panel.SetActive(false);
    }

    public void OpenSettings()
    {
        main_panel.SetActive(true);
    }
}
