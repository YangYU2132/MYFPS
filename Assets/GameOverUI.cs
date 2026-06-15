using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class GameOverUI : MonoBehaviour
{
    [Header("UI References")]
    public GameObject gameOverPanel;    // 游戏结束面板
    public GameObject adPanel;          // 广告面板
    public Text countdownText;          // 倒计时文本（替换之前的text变量，明确用途）

    [Header("Buttons")]
    public Button restartButton;
    public Button exitButton;
    public Button watchAdButton;

    [Header("Player Reference")]
    public PlayerHealth playerHealth;   // 手动拖入玩家的PlayerHealth组件

    private int countdownTime = 10;     // 倒计时秒数

    void Start()
    {
        // 初始化面板状态
        gameOverPanel.SetActive(false);
        adPanel.SetActive(false);

        // 动态绑定按钮事件
        restartButton.onClick.AddListener(RestartGame);
        exitButton.onClick.AddListener(ExitGame);
        watchAdButton.onClick.AddListener(ShowAdPanel); // 绑定观看广告按钮
    }

    // 显示广告面板并开始倒计时
    public void ShowAdPanel()
    {
        Debug.Log("显示广告面板，开始倒计时...");
        gameOverPanel.SetActive(false); // 隐藏游戏结束面板
        adPanel.SetActive(true);        // 显示广告面板
        countdownTime = 15;             // 重置倒计时
        StartCoroutine(CountdownCoroutine()); // 启动倒计时协程
    }

    // 倒计时协程
    // 在GameOverUI脚本中
    IEnumerator CountdownCoroutine()
    {
        while (countdownTime > 0)
        {
            // 关键：用倒计时秒数更新文本（必须包含变量countdownTime）
            countdownText.text = $"{countdownTime}秒后复活"; 
            yield return new WaitForSecondsRealtime(1f); // 等待1秒（不受Time.timeScale影响）
            countdownTime--; // 秒数减1
        }

        // 倒计时结束后文本提示
        countdownText.text = "倒计时结束，复活中...";
        RevivePlayer(); // 调用复活方法
    }


    public void ShowGameOver()
    {
        Debug.Log("GameOverUI: ShowGameOver called."); // 调试日志

        // 暂停游戏
        // Time.timeScale 控制游戏时间的流逝速度。
        // 0 表示完全暂停，1 表示正常速度。
        Time.timeScale = 0f;
        Debug.Log("GameOverUI: Game paused (Time.timeScale = 0).");

        // 显示游戏结束面板
        gameOverPanel.SetActive(true);
        Debug.Log("GameOverUI: GameOverPanel activated.");
    }

    // 复活玩家
    void RevivePlayer()
    {
        adPanel.SetActive(false); // 隐藏广告面板
        Time.timeScale = 1f;      // 恢复游戏时间

        // 重置玩家状态（HP=50，激活玩家）
        playerHealth.Resurrect(20); // 调用PlayerHealth中的复活方法
    }

    // 重新开始游戏（保持不变）
    public void RestartGame()
    {
        Debug.Log("重新开始游戏");
        Time.timeScale = 1f;
        ScoreText.score = 0;
        UnityEngine.SceneManagement.SceneManager.LoadScene(UnityEngine.SceneManagement.SceneManager.GetActiveScene().buildIndex);
    }

    // 退出游戏（保持不变）
    public void ExitGame()
    {
        Debug.Log("退出游戏");
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}