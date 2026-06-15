using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class GameOverUI : MonoBehaviour
{
    [Header("UI References")]
    public GameObject gameOverPanel;    // ��Ϸ�������
    public GameObject adPanel;          // ������
    public Text countdownText;          // ����ʱ�ı����滻֮ǰ��text��������ȷ��;��

    [Header("Buttons")]
    public Button restartButton;
    public Button exitButton;
    public Button watchAdButton;

    [Header("Player Reference")]
    public PlayerHealth playerHealth;   // �ֶ�������ҵ�PlayerHealth���

    private int countdownTime = 10;     // ����ʱ����

    void Start()
    {
        // ��ʼ�����״̬
        gameOverPanel.SetActive(false);
        adPanel.SetActive(false);

        // ��̬�󶨰�ť�¼�
        restartButton.onClick.AddListener(RestartGame);
        exitButton.onClick.AddListener(ExitGame);
        watchAdButton.onClick.AddListener(ShowAdPanel); // �󶨹ۿ���水ť
    }

    // ��ʾ�����岢��ʼ����ʱ
    public void ShowAdPanel()
    {
        Debug.Log("��ʾ�����壬��ʼ����ʱ...");
        gameOverPanel.SetActive(false); // ������Ϸ�������
        adPanel.SetActive(true);        // ��ʾ������
        countdownTime = 15;             // ���õ���ʱ
        StartCoroutine(CountdownCoroutine()); // ��������ʱЭ��
    }

    // ����ʱЭ��
    // ��GameOverUI�ű���
    IEnumerator CountdownCoroutine()
    {
        while (countdownTime > 0)
        {
            // �ؼ����õ���ʱ���������ı��������������countdownTime��
            countdownText.text = $"{countdownTime}��󸴻�";
            yield return new WaitForSecondsRealtime(1f); // �ȴ�1�루����Time.timeScaleӰ�죩
            countdownTime--; // ������1
        }

        // ����ʱ�������ı���ʾ
        countdownText.text = "����ʱ������������...";
        RevivePlayer(); // ���ø����
    }


    public void ShowGameOver()
    {
        Debug.Log("GameOverUI: ShowGameOver called."); // ������־

        // ��ͣ��Ϸ
        // Time.timeScale ������Ϸʱ��������ٶȡ�
        // 0 ��ʾ��ȫ��ͣ��1 ��ʾ�����ٶȡ�
        Time.timeScale = 0f;
        Debug.Log("GameOverUI: Game paused (Time.timeScale = 0).");

        // ��ʾ��Ϸ�������
        gameOverPanel.SetActive(true);
        Debug.Log("GameOverUI: GameOverPanel activated.");
    }

    // �������
    void RevivePlayer()
    {
        adPanel.SetActive(false); // ���ع�����
        Time.timeScale = 1f;      // �ָ���Ϸʱ��

        // �������״̬��HP=50��������ң�
        playerHealth.Resurrect(20); // ����PlayerHealth�еĸ����
    }

    // ���¿�ʼ��Ϸ�����ֲ��䣩
    public void RestartGame()
    {
        Debug.Log("���¿�ʼ��Ϸ");
        Time.timeScale = 1f;
        ScoreText.score = 0;
        UnityEngine.SceneManagement.SceneManager.LoadScene(UnityEngine.SceneManagement.SceneManager.GetActiveScene().buildIndex);
    }

    // �˳���Ϸ�����ֲ��䣩
    public void ExitGame()
    {
        Debug.Log("�˳���Ϸ");
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}