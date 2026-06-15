using System.Collections;
using UnityEngine;

public class DayNightCycle : MonoBehaviour
{
    // 1. 在 Inspector 面板中把场景里的 Directional Light 拖到这里
    public Light mainLight;

    // --- 配置参数 (可在 Inspector 调整) ---
    [Header("时间设置")]
    public float waitTime = 20f;      // 保持全亮或全黑的等待时间 (秒)
    public float fadeDuration = 3f;   // 变亮/变黑的过渡时间 (秒)

    [Header("亮度设置")]
    public float maxIntensity = 1.0f; // 最亮时的强度
    public float minIntensity = 0.1f; // 最暗时的强度 (不建议设为0，否则什么都看不见)

    void Start()
    {
        // 启动昼夜循环协程
        StartCoroutine(DayNightLoop());
    }

    IEnumerator DayNightLoop()
    {
        while (true) // 无限循环
        {
            // --- 阶段 1: 白天保持 ---
            SetLightIntensity(maxIntensity);
            yield return new WaitForSeconds(waitTime);

            // --- 阶段 2: 渐渐变黑 ---
            yield return FadeLight(maxIntensity, minIntensity);
            Debug.Log("天黑了");

            // --- 阶段 3: 黑夜保持 ---
            yield return new WaitForSeconds(waitTime);

            // --- 阶段 4: 渐渐变亮 ---
            yield return FadeLight(minIntensity, maxIntensity);
            Debug.Log("天亮了");
        }
    }

    // 渐变函数：从 startVal 变到 endVal
    IEnumerator FadeLight(float startVal, float endVal)
    {
        float timer = 0f;
        while (timer < fadeDuration)
        {
            timer += Time.deltaTime;
            // 计算进度 (0 到 1)
            float t = timer / fadeDuration;

            // 平滑插值改变光照强度
            if (mainLight != null)
            {
                mainLight.intensity = Mathf.Lerp(startVal, endVal, t);
            }

            yield return null; // 等待下一帧
        }

        // 确保最后数值准确
        if (mainLight != null) mainLight.intensity = endVal;
    }

    // 辅助函数：瞬间设置亮度
    void SetLightIntensity(float val)
    {
        if (mainLight != null) mainLight.intensity = val;
    }
}