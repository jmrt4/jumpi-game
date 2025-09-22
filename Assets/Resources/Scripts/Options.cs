using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class Options : MonoBehaviour
{
    public GameObject mainPanelCanvas;
    public GameObject subPanelCanvas;
    public AudioClip buttonSound;
    public Slider musicSlider;
    public Slider soundSlider;

    private static AudioSource audioSource;

    void Start()
    {
        if (audioSource == null)
        {
            GameObject gameObject = new GameObject("ButtonSoundSource");
            audioSource = gameObject.AddComponent<AudioSource>();
        }

        if (musicSlider != null && soundSlider != null)
        {
            float musicVolume = PlayerPrefs.GetFloat("MusicVolume", 1f);
            float soundVolume = PlayerPrefs.GetFloat("SoundVolume", 1f);

            musicSlider.value = musicVolume;
            soundSlider.value = soundVolume;

            musicSlider.onValueChanged.AddListener(setMusicVolume);
            soundSlider.onValueChanged.AddListener(setSoundVolume);
        }

        if (!isMobile())
        {
            GameObject gameObject = GameObject.Find("Fixed Joystick");
            gameObject.SetActive(false);
            gameObject = GameObject.Find("JumpButton");
            gameObject.SetActive(false);
        }
    }

    private void playButtonSound()
    {
        audioSource.PlayOneShot(buttonSound);
    }

    public void startOptionsPanel()
    {
        playButtonSound();
        Time.timeScale = 0;
        mainPanelCanvas.SetActive(true);
    }

    public void backToGame()
    {
        playButtonSound();
        Time.timeScale = 1;
        mainPanelCanvas.SetActive(false);
    }

    public void goToMainMenu()
    {
        playButtonSound();
        Time.timeScale = 1;
        SceneManager.LoadScene("MainScene");
    }

    public void quitGame()
    {
        playButtonSound();
        Application.Quit();
    }

    public void goToSubPanel()
    {
        playButtonSound();
        mainPanelCanvas.SetActive(false);
        subPanelCanvas.SetActive(true);

        if (subPanelCanvas.name == "LevelCanvas")
        {
            for (int level = 1; level <= 4; level++)
            {
                int totalScore = 0;

                for (int sublevel = 1; sublevel <= 2; sublevel++)
                {
                    totalScore += PlayerPrefs.GetInt("Level" + level + "_" + sublevel, 0);
                }

                GameObject worldButton = GameObject.Find("World" + level);
                TextMeshProUGUI worldText = worldButton.GetComponentInChildren<TextMeshProUGUI>();

                string[] splitText = worldText.text.Split('/');
                splitText[0] = totalScore.ToString().Trim();
                worldText.text = splitText[0].Trim() + " / " + splitText[1].Trim();
            }
        }

        if (subPanelCanvas.name == "SettingCanvas")
        {
            setButtons(PlayerPrefs.GetString("PlayerSkin", "VirtualGuy_0").Replace("_0", ""));
        }
    }

    public void backToMainPanel()
    {
        playButtonSound();
        subPanelCanvas.SetActive(false);
        mainPanelCanvas.SetActive(true);
    }

    public void setMusicVolume(float value)
    {
        //musicSource.volume = value;
        PlayerPrefs.SetFloat("MusicVolume", value);
        PlayerPrefs.Save();
    }

    public void setSoundVolume(float value)
    {
        audioSource.volume = value;
        PlayerPrefs.SetFloat("SoundVolume", value);
        PlayerPrefs.Save();
    }

    public void setSkin(string value)
    {
        PlayerPrefs.SetString("PlayerSkin", value);
        PlayerPrefs.Save();
    }

    private bool isMobile()
    {
        return Application.platform == RuntimePlatform.Android || Application.platform == RuntimePlatform.IPhonePlayer;
    }

    public void goToWorld1()
    {
        SceneManager.LoadScene("Level1_1");
    }

    public void goToWorld2()
    {
        SceneManager.LoadScene("Level2_1");
    }

    public void goToWorld3()
    {
        SceneManager.LoadScene("Level3_1");
    }

    public void goToWorld4()
    {
        SceneManager.LoadScene("Level4_1");
    }

    private void setButtons(string buttonName)
    {
        GameObject gameObject;
        Image image;
        Button button;
        string[] skins = { "VirtualGuy", "MaskDude", "NinjaFrog", "PinkMan" };

        foreach (string skin in skins)
        {
            gameObject = GameObject.Find(skin);

            image = gameObject.GetComponent<Image>();
            image.color = Color.white;

            button = gameObject.GetComponent<Button>();
            button.interactable = true;
        }

        gameObject = GameObject.Find(buttonName);

        image = gameObject.GetComponent<Image>();
        image.color = Color.gray;

        button = gameObject.GetComponent<Button>();
        button.interactable = false;
    }

    public void setVirtualGuy()
    {
        PlayerPrefs.SetString("PlayerSkin", "VirtualGuy_0");

        setButtons("VirtualGuy");
    }

    public void setMaskDude()
    {
        PlayerPrefs.SetString("PlayerSkin", "MaskDude_0");

        setButtons("MaskDude");
    }

    public void setNinjaFrog()
    {
        PlayerPrefs.SetString("PlayerSkin", "NinjaFrog_0");

        setButtons("NinjaFrog");
    }

    public void setPinkMan()
    {
        PlayerPrefs.SetString("PlayerSkin", "PinkMan_0");

        setButtons("PinkMan");
    }

}
