using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class LogionAndRegister : MonoBehaviour
{
    // --- 登陆界面 ---
    public InputField userName;
    public InputField password;

    // --- 注册界面 ---
    public InputField RuserName;
    public InputField Rpassword;
    public InputField ConfirmPassword;

    // --- 设置界面组件 ---
    [Header("设置界面组件")]
    public Toggle muteToggle;       // 静音复选框
    public Slider volumeSlider;     // 音量大小滑块
    public Button closeButton;      // 关闭按钮 (如果有)

    // --- 界面面板控制 ---
    [Header("界面面板")]
    public GameObject RegisterPanel;
    public GameObject SettingPanel;
    public GameObject BG;           // 背景或主菜单面板

    // --- 音频控制 ---
    [Header("音频控制")]
    public AudioSource bgmAudio;    // 背景音乐源
    [Header("语音控制")]
    public AudioSource voiceAudio;  // 【新增】专门用来播放进入页面语音的源

    string user;
    string pass;

    void Start()
    {
        // 1. 初始化界面状态
        BG.SetActive(true);
        RegisterPanel.SetActive(false);
        SettingPanel.SetActive(false);

        // 2. 获取音频组件 (如果没拖拽，尝试自动获取)
        if (bgmAudio == null)
            bgmAudio = GetComponent<AudioSource>();

        // ==========================================
        // 【重点】在这里设置默认值并同步 UI
        // ==========================================

        // A. 设置默认音量为 50% (0.5f)
        float defaultVolume = 0.5f;
        bgmAudio.volume = defaultVolume;
        volumeSlider.value = defaultVolume;

        // B. 设置默认为“不静音” (false)
        bool isMuted = false;
        bgmAudio.mute = isMuted;
        muteToggle.isOn = isMuted;

        // ==========================================
        // 【新增】双向联动逻辑
        // ==========================================

        // 1. 监听音量滑块变化 -> 控制静音勾选框
        volumeSlider.onValueChanged.AddListener((value) => {
            bgmAudio.volume = value;
            if (value <= 0f)
            {
                muteToggle.isOn = true;
            }
            else
            {
                muteToggle.isOn = false;
            }
        });

        // 2. 监听静音勾选框变化 -> 控制音量滑块位置
        muteToggle.onValueChanged.AddListener((isOn) => {
            if (isOn)
            {
                bgmAudio.volume = 0f;
                volumeSlider.value = 0f;
            }
            else
            {
                float restoreVolume = 0.5f;
                bgmAudio.volume = restoreVolume;
                volumeSlider.value = restoreVolume;
            }
        });

        // ==========================================
        // 【新增】一进入页面自动播放语音
        // ==========================================
        if (voiceAudio != null)
        {
            voiceAudio.Play(); // 页面加载完成时直接播放
        }
    }

    // --- 以下功能逻辑保持不变 ---

    public void OpenRegisterPanel()
    {
        RegisterPanel.SetActive(true);
        BG.SetActive(false);
    }

    public void ConfirmRegister()
    {
        user = RuserName.text;
        pass = Rpassword.text;
        if (pass == ConfirmPassword.text)
        {
            RegisterPanel.SetActive(false);
            Debug.Log("注册成功");
            BG.SetActive(true);
        }
        else
        {
            Debug.Log("密码不一致");
            Rpassword.text = "";
            ConfirmPassword.text = "";
        }
        RuserName.text = "";
    }

    public void LoginButton()
    {
        if (userName.text == user && password.text == pass)
        {
            PlayerPrefs.SetString("LoggedInUser", userName.text);
            PlayerPrefs.Save();
            SceneManager.LoadScene(1);
            Debug.Log("登录成功");
        }
        else
        {
            Debug.Log("用户名或密码错误");
        }
        userName.text = "";
        password.text = "";
    }

    public void SettingButton()
    {
        SettingPanel.SetActive(true);
        BG.SetActive(false);
    }

    public void CloseButton()
    {
        SettingPanel.SetActive(false);
        BG.SetActive(true);
    }

    public void QuitGame()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}