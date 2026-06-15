using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerShot : MonoBehaviour
{
    float t = 0;
    public Transform[] trs = new Transform[5]; // 炮口位置
    bool[] isFire = new bool[3]; // 0:单炮 1:双炮 2:四炮
    public SpriteRenderer spriteRenderer;
    public PlayerMove playerMove;
    // 引用玩家健康脚本（用于回血和无敌）
    public PlayerHealth playerHealth;
    // 无敌状态标记
    public bool isInvincible = false;

    // 游戏开始默认开启单炮口
    void Start()
    {
        isFire[0] = true;
        isFire[1] = false;
        isFire[2] = false;
        // 初始显示单炮飞机图片
        if (playerMove != null && playerMove.sprites.Length > 0)
        {
            spriteRenderer.sprite = playerMove.sprites[0];
        }
    }

    void Update()
    {
        t += Time.deltaTime;
        if (t > 0.4f) // 子弹发射间隔
        {
            t = 0f;
            if (isFire[0]) // 单炮
            {
                GameObject buttle = Instantiate(Resources.Load("PlayButtle")) as GameObject;
                buttle.transform.position = trs[0].position;
            }
            else if (isFire[1]) // 双炮
            {
                for (int i = 1; i < 3; i++)
                {
                    GameObject buttle = Instantiate(Resources.Load("PlayButtle")) as GameObject;
                    buttle.transform.position = trs[i].position;
                }
            }
            else if (isFire[2]) // 四炮
            {
                for (int i = 1; i < 5; i++)
                {
                    GameObject buttle = Instantiate(Resources.Load("PlayButtle")) as GameObject;
                    buttle.transform.position = trs[i].position;
                }
            }
        }
    }

    // 道具1：双炮口（持续10秒）
    public void ActivateDoubleGun()
    {
        // 切换到双炮模式
        isFire[0] = false;
        isFire[1] = true;
        isFire[2] = false;
        // 切换对应飞机图片
        if (playerMove != null && playerMove.sprites.Length > 1)
        {
            spriteRenderer.sprite = playerMove.sprites[1];
        }
        // 10秒后恢复单炮
        StartCoroutine(ResetToSingleGunAfter(10f));
    }

    // 道具2：四炮口（持续10秒）
    public void ActivateFourGun()
    {
        // 切换到四炮模式
        isFire[0] = false;
        isFire[1] = false;
        isFire[2] = true;
        // 切换对应飞机图片
        if (playerMove != null && playerMove.sprites.Length > 2)
        {
            spriteRenderer.sprite = playerMove.sprites[2];
        }
        // 10秒后恢复单炮
        StartCoroutine(ResetToSingleGunAfter(10f));
    }

    // 协程：限时后恢复单炮口
    IEnumerator ResetToSingleGunAfter(float duration)
    {
        yield return new WaitForSeconds(duration);
        // 恢复单炮模式
        isFire[0] = true;
        isFire[1] = false;
        isFire[2] = false;
        // 恢复单炮飞机图片
        if (playerMove != null && playerMove.sprites.Length > 0)
        {
            spriteRenderer.sprite = playerMove.sprites[0];
        }
    }

    // 道具3：无敌10秒
    public void ActivateInvincible()
    {
        isInvincible = true;
        // 无敌状态闪烁效果（可选）
        StartCoroutine(InvincibleEffect(10f));
    }

    IEnumerator InvincibleEffect(float duration)
    {
        float timer = 0;
        while (timer < duration)
        {
            // 每0.1秒切换透明度（闪烁）
            spriteRenderer.color = new Color(1, 1, 1, (timer % 0.2f < 0.1f) ? 0.5f : 1f);
            timer += Time.deltaTime;
            yield return null;
        }
        // 结束无敌，恢复正常
        isInvincible = false;
        spriteRenderer.color = new Color(1, 1, 1, 1);
    }

    // 道具4：回血10
    public void HealHP()
    {
        if (playerHealth != null)
        {
            playerHealth.HP = Mathf.Min(playerHealth.HP + 10, 100); // 上限100
            playerHealth.slider.value = playerHealth.HP; // 更新血条
        }
    }
}