using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PlayerHealth : MonoBehaviour
{
    public Slider slider;
    public Text text;
    public float HP = 100; // 修正初始HP为合理值（如100）

    public GameOverUI gameOverUI;

    // 复活方法（供GameOverUI调用）
    public void Resurrect(float reviveHP)
    {
        HP = reviveHP; // 设置复活后的血量（50）
        slider.value = HP; // 更新血条
        text.text = HP.ToString(); // 更新文本

        // 如果玩家被销毁，需要重新生成（如果是隐藏则激活）
        if (gameObject.activeSelf == false)
        {
            gameObject.SetActive(true); // 激活玩家
        }

        // 重置其他状态（如无敌时间可选）
        //StartCoroutine(InvincibleTime(2f)); // 复活后无敌2秒
    }

    void Update()
    {
        if (HP <= 0)
        {
            slider.value = 0;
            gameObject.SetActive(false); // 隐藏玩家（代替Destroy，方便复活）

            // 播放特效和音效（保持不变）
            GameObject e3 = Instantiate(Resources.Load("E3")) as GameObject;
            e3.transform.position = transform.position;
            Destroy(e3, 2);
            GameObject.Find("AudioManage").GetComponent<AudioManagerS>().Playaud(4);

            gameOverUI.ShowGameOver();
        }
        else
        {
            slider.value = HP;
            text.text = HP.ToString();
        }
    }

    // 碰撞检测（保持不变，注意扣血数值与HP初始值匹配）
    private void OnTriggerEnter(Collider o)
    {
        // 如果无敌，直接返回，不处理伤害
        if (GetComponent<PlayerShot>().isInvincible)
            return;

        if (o.tag == "Enemy")
        {
            Destroy(o.gameObject);
            GameObject e1 = Instantiate(Resources.Load("E1")) as GameObject;
            e1.transform.position = o.transform.position;
            Destroy(e1, 2);
            ScoreText.score += 3;
            HP -= 5; // 扣5点血（配合初始100合理）
            GameObject.Find("AudioManage").GetComponent<AudioManagerS>().Playaud(0);
        }
        if (o.tag == "EnemyButtle")
        {
            Destroy(o.gameObject);
            GameObject e2 = Instantiate(Resources.Load("E2")) as GameObject;
            e2.transform.position = o.transform.position;
            Destroy(e2, 2);
            ScoreText.score += 2;
            HP -= 4; // 扣4点血
            GameObject.Find("AudioManage").GetComponent<AudioManagerS>().Playaud(1);
        }
    }
}