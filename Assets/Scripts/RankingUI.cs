using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.EventSystems;
using System.Collections.Generic;
using System.Linq;

public class RankingUI : MonoBehaviour
{
    [Header("背景图片")]
    public Texture2D background;

    [Header("前三名奖牌图片")]
    public Texture2D rankIcon1;
    public Texture2D rankIcon2;
    public Texture2D rankIcon3;

    [Header("样式（仅返回按钮使用 buttonStyle）")]
    public GUIStyle titleStyle;
    public GUIStyle headerStyle;
    public GUIStyle rankStyle;
    public GUIStyle nameStyle;
    public GUIStyle killStyle;
    public GUIStyle buttonStyle;

    [Header("排行榜预设数据")]
    public string[] defaultNames = new string[] { "张三", "李四", "王五", "赵六", "钱七" };
    public int[] defaultKills = new int[] { 88, 65, 42, 30, 15 };

    [Header("蒙版设置")]
    public Color maskColor = new Color(0.1f, 0.1f, 0.1f, 0.6f);

    private List<PlayerRecord> records = new List<PlayerRecord>();
    private float scaleX = 1f;
    private float scaleY = 1f;

    private float titleY = 60f;
    private float contentStartY = 140f;
    private float headerY = 160f;
    private float listStartY = 240f;
    private float rowHeight = 100f;
    private float backButtonY = 805f;

    private float contentX = 250f;
    private float contentW = 1420f;
    private float contentPaddingTop = 20f;
    private float contentPaddingBottom = 30f;

    private float iconSize = 72f;
    private float rankColX = 350f;
    private float rankColW = 300f;
    private float nameColX = 750f;
    private float nameColW = 500f;
    private float killColX = 1350f;
    private float killColW = 300f;

    private Texture2D pixelTex;
    private Texture2D btnBgTex;

    private struct PlayerRecord
    {
        public string playerName;
        public int killCount;
    }

    void Awake()
    {
        // ========== 【关键】强制解锁鼠标 ==========
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        // =======================================

        // 确保 EventSystem 存在
        EnsureEventSystem();
    }

    void Start()
    {
        scaleX = Screen.width / 1920f;
        scaleY = Screen.height / 1080f;

        pixelTex = new Texture2D(1, 1);
        pixelTex.SetPixel(0, 0, Color.white);
        pixelTex.Apply();

        InitTextStyle(titleStyle, 48);
        InitTextStyle(headerStyle, 32);
        InitTextStyle(rankStyle, 30);
        InitTextStyle(nameStyle, 30);
        InitTextStyle(killStyle, 30);

        InitButtonStyle();
        LoadRankingData();
    }

    void EnsureEventSystem()
    {
        var eventSystems = FindObjectsOfType<EventSystem>();
        foreach (var es in eventSystems)
        {
            if (es.gameObject.scene.name != gameObject.scene.name)
            {
                Destroy(es.gameObject);
            }
        }

        if (FindObjectOfType<EventSystem>() == null)
        {
            var go = new GameObject("EventSystem");
            go.AddComponent<EventSystem>();
            go.AddComponent < StandaloneInputModule > ();
        }
    }

    void InitTextStyle(GUIStyle style, int fontSize)
    {
        if (style == null) return;

        style.fontSize = fontSize;
        style.alignment = TextAnchor.MiddleCenter;

        style.normal.textColor = Color.white;
        style.hover.textColor = Color.white;
        style.active.textColor = Color.white;
        style.focused.textColor = Color.white;
        style.onNormal.textColor = Color.white;
        style.onHover.textColor = Color.white;
        style.onActive.textColor = Color.white;
        style.onFocused.textColor = Color.white;

        style.normal.background = null;
        style.hover.background = null;
        style.active.background = null;
        style.focused.background = null;
        style.onNormal.background = null;
        style.onHover.background = null;
        style.onActive.background = null;
        style.onFocused.background = null;
    }

    void InitButtonStyle()
    {
        if (buttonStyle == null)
        {
            buttonStyle = new GUIStyle(GUI.skin.button);
        }

        if (buttonStyle.normal.background == null)
        {
            btnBgTex = new Texture2D(1, 1);
            btnBgTex.SetPixel(0, 0, new Color(0.15f, 0.15f, 0.15f, 0.85f));
            btnBgTex.Apply();

            buttonStyle.normal.background = btnBgTex;
            buttonStyle.hover.background = btnBgTex;
            buttonStyle.active.background = btnBgTex;
            buttonStyle.onNormal.background = btnBgTex;
            buttonStyle.onHover.background = btnBgTex;
            buttonStyle.onActive.background = btnBgTex;

            buttonStyle.fontSize = 32;
            buttonStyle.alignment = TextAnchor.MiddleCenter;
            buttonStyle.normal.textColor = Color.white;
            buttonStyle.hover.textColor = Color.yellow;
            buttonStyle.active.textColor = Color.white;
            buttonStyle.border = new RectOffset(10, 10, 10, 10);
        }
    }

    void LoadRankingData()
    {
        records.Clear();
        for (int i = 0; i < defaultNames.Length && i < defaultKills.Length; i++)
        {
            records.Add(new PlayerRecord { playerName = defaultNames[i], killCount = defaultKills[i] });
        }

        string currentPlayer = PlayerPrefs.GetString("CurrentPlayerName", "");
        int currentKills = PlayerPrefs.GetInt("CurrentKills", 0);

        if (!string.IsNullOrEmpty(currentPlayer) && currentKills > 0)
        {
            records.Add(new PlayerRecord { playerName = currentPlayer, killCount = currentKills });
        }

        records = records.OrderByDescending(r => r.killCount).ToList();
        if (records.Count > 8) records = records.GetRange(0, 8);
    }

    void OnGUI()
    {
        if (background != null)
        {
            GUI.DrawTexture(new Rect(0, 0, Screen.width, Screen.height), background, ScaleMode.StretchToFill);
        }

        GUI.Label(ScaleRect(0, titleY, 1920f, 80f), "击 杀 排 行 榜", titleStyle);

        float dataRows = records.Count > 0 ? records.Count : 1;
        float contentH = contentPaddingTop + 60f + dataRows * rowHeight + contentPaddingBottom;
        Rect maskRect = ScaleRect(contentX, contentStartY, contentW, contentH);
        DrawMask(maskRect, maskColor);

        GUI.Label(ScaleRect(rankColX, headerY, rankColW, 60f), "排 名", headerStyle);
        GUI.Label(ScaleRect(nameColX, headerY, nameColW, 60f), "玩 家 账 号", headerStyle);
        GUI.Label(ScaleRect(killColX, headerY, killColW, 60f), "击 杀 数", headerStyle);

        if (records.Count > 0)
        {
            for (int i = 0; i < records.Count; i++)
            {
                float rowY = listStartY + i * rowHeight;
                DrawRankRow(i, rowY);
            }
        }
        else
        {
            GUI.Label(ScaleRect(nameColX, listStartY, nameColW, rowHeight), "暂无数据", nameStyle);
        }

        DrawBackButton();
    }

    void DrawMask(Rect rect, Color color)
    {
        Color prevColor = GUI.color;
        GUI.color = color;
        GUI.DrawTexture(rect, pixelTex, ScaleMode.StretchToFill);
        GUI.color = prevColor;
    }

    void DrawRankRow(int rank, float rowY)
    {
        Texture2D icon = GetRankIcon(rank);
        Rect rankRect = ScaleRect(rankColX, rowY, rankColW, rowHeight);

        if (icon != null)
        {
            float iconW = iconSize * scaleX;
            float iconH = iconSize * scaleY;

            float iconX = rankRect.x + (rankRect.width - iconW) * 0.5f;
            float iconY = rankRect.y + (rankRect.height - iconH) * 0.5f;

            GUI.DrawTexture(new Rect(iconX, iconY, iconW, iconH), icon, ScaleMode.ScaleToFit);
        }
        else
        {
            GUI.Label(rankRect, $"第 {rank + 1} 名", rankStyle);
        }

        Rect nameRect = ScaleRect(nameColX, rowY, nameColW, rowHeight);
        GUI.Label(nameRect, records[rank].playerName, nameStyle);

        Rect killRect = ScaleRect(killColX, rowY, killColW, rowHeight);
        GUI.Label(killRect, records[rank].killCount.ToString(), killStyle);
    }

    void DrawBackButton()
    {
        string backText = "返 回";
        Vector2 size = buttonStyle.CalcSize(new GUIContent(backText));

        float btnW = Mathf.Max(size.x + 60f * scaleX, 200f * scaleX);
        float btnH = Mathf.Max(size.y + 30f * scaleY, 70f * scaleY);
        float btnX = (Screen.width - btnW) * 0.5f;

        Rect btnRect = new Rect(btnX, backButtonY * scaleY, btnW, btnH);

        if (GUI.Button(btnRect, backText, buttonStyle))
        {
            SceneManager.LoadScene(2);
        }
    }

    Texture2D GetRankIcon(int rank)
    {
        return rank switch
        {
            0 => rankIcon1,
            1 => rankIcon2,
            2 => rankIcon3,
            _ => null
        };
    }

    Rect ScaleRect(float x, float y, float w, float h)
    {
        return new Rect(x * scaleX, y * scaleY, w * scaleX, h * scaleY);
    }
}