using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WeaponControl : MonoBehaviour
{
    // --- 原有变量 ---
    public GameObject FirePoint;      // 发射位置
    public GameObject BulletPre;      // 子弹预制体
    public GameObject FirePre;        // 火焰效果 (如果是ParticleSystem，建议改为下面的用法)
    public float bulletInterval = 0.3f; // 攻击间隔

    // --- 新增变量 ---
    [Header("音效控制")]
    public AudioSource gunAudio;      // 拖入挂载了枪声的AudioSource组件

    private float timer = 0;
    private PlayerControl pc;
    private RecoilControl rc;

    void Start()
    {
        rc = GetComponent<RecoilControl>();
        pc = GetComponent<PlayerControl>();

        // 自动获取 AudioSource (如果没有手动拖拽的话)
        if (gunAudio == null)
        {
            gunAudio = GetComponent<AudioSource>();
        }
    }

    void Update()
    {
        timer += Time.deltaTime;

        // 判断条件：按下左键 + 冷却时间到了 + 玩家没有处于高速状态(如冲刺)
        if (Input.GetMouseButton(0) && timer >= bulletInterval && !pc.highSpeed)
        {
            timer = 0; // 重置计时器

            // 1. 后坐力逻辑
            rc.Fire();

            // 2. 播放音效 (核心修改点)
            if (gunAudio != null)
            {
                gunAudio.Play();
            }

            // 3. 发射子弹
            Instantiate(BulletPre, FirePoint.transform.position, FirePoint.transform.rotation);

            // 4. 火焰效果
            // 注意：如果 FirePre 是 ParticleSystem，建议直接用 Play() 而不是 Instantiate，性能更好
            var effect = Instantiate(FirePre, FirePoint.transform.position, FirePoint.transform.rotation);
            Destroy(effect, 0.1f);
        }
    }
}