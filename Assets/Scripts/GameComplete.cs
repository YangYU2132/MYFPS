using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.EventSystems;

public class GameComplete : MonoBehaviour
{
    public Texture2D background;
    public GUIStyle buttonStyle;

    private float scaleX, scaleY;
    private Texture2D btnBgTex;

    void Awake()
    {
        Time.timeScale = 1f;
        Cursor.visible = true;  // 【关键】强制显示鼠标
        Cursor.lockState = CursorLockMode.None;  // 【关键】解锁鼠标

        // 强制清理并重建 EventSystem
        RebuildEventSystem();
    }

    void Start()
    {
        scaleX = Screen.width / 1920f;
        scaleY = Screen.height / 1080f;
        InitButtonStyle();
    }

    void Update()
    {
        // 每帧强制显示鼠标（防止被其他系统覆盖）
        if (!Cursor.visible)
        {
            Cursor.visible = true;
            Cursor.lockState = CursorLockMode.None;
        }
    }

    /// <summary>
    /// 重建 EventSystem，兼容 Unity 2022
    /// </summary>
    void RebuildEventSystem()
    {
        // 1. 销毁所有旧的
        var oldSystems = FindObjectsOfType<EventSystem>();
        foreach (var es in oldSystems)
        {
            Destroy(es.gameObject);
        }

        // 2. 创建新的 EventSystem
        var esGo = new GameObject("EventSystem");
        var eventSystem = esGo.AddComponent<EventSystem>();

        // 3. 【关键】Unity 2022 需要 BaseInputModule 的子类
        // 方式A：使用旧的 StandaloneInputModule（兼容旧项目）
        var standalone = esGo.AddComponent <StandaloneInputModule > ();

        // 方式B：如果使用新 Input System，用下面这行替换上面的
        // var inputSystem = esGo.AddComponent<<UnityEngine.InputSystem.UI.InputSystemUIInputModule>();

        // 4. 【关键】强制启用鼠标输入
        standalone.forceModuleActive = true;

        Debug.Log($"[GameComplete] EventSystem 重建完成，鼠标可见: {Cursor.visible}");
    }

    void OnGUI()
    {
        if (background != null)
        {
            GUI.DrawTexture(new Rect(0, 0, Screen.width, Screen.height), background, ScaleMode.StretchToFill);
        }

        // 重新游戏
        if (GUI.Button(ScaleRect(788f, 650f, 333.3f, 120f), "重新游戏", buttonStyle))
        {
            SceneManager.LoadScene(1);
        }

        // 排行榜
        if (GUI.Button(ScaleRect(788f, 800f, 333.3f, 120f), "排行榜", buttonStyle))
        {
            SceneManager.LoadScene(3);
        }

        // 结束游戏
        if (GUI.Button(ScaleRect(788f, 950f, 333.3f, 120f), "结束游戏", buttonStyle))
        {
            SceneManager.LoadScene(0);
        }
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
            btnBgTex.SetPixel(0, 0, new Color(0.3f, 0.3f, 0.3f, 0.9f));
            btnBgTex.Apply();

            buttonStyle.normal.background = btnBgTex;
            buttonStyle.hover.background = btnBgTex;
            buttonStyle.active.background = btnBgTex;
            buttonStyle.fontSize = 28;
            buttonStyle.alignment = TextAnchor.MiddleCenter;
        }
    }

    Rect ScaleRect(float x, float y, float w, float h)
    {
        return new Rect(x * scaleX, y * scaleY, w * scaleX, h * scaleY);
    }

   
}