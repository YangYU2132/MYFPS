using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class PlayerHUD : MonoBehaviour
{
    public PlayerControl player;
    public TextMeshProUGUI hpText;
    public Image hpFill;
    public TextMeshProUGUI killCountText;

    private int killCount;
    private bool isDead = false;

    void Start()
    {
        if (player == null)
            player = FindObjectOfType<PlayerControl>();
    }

    void Update()
    {
        if (player == null || isDead) return;

        float hp = Mathf.Max(0, player.playerHP);
        float maxHP = player.maxHP;

        hpFill.fillAmount = hp / maxHP;
        hpText.text = $"HP {hp:F0} / {maxHP}";
        killCountText.text = $"Kill Count: {killCount}";

        // ========== ÕÊº“À¿Õˆ£¨”Œœ∑Ω· ¯ ==========
        if (hp <= 0 && !isDead)
        {
            isDead = true;
            Debug.Log("[PlayerHUD] ÕÊº“À¿Õˆ£°");
            SceneManager.LoadScene(2);
        }
        // =======================================
    }

    public void AddKill()
    {
        killCount++;
    }

    public int GetKillCount()
    {
        return killCount;
    }
}