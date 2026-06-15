using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 玩家子弹移动
/// </summary>

public class PlayerButtleMove : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        transform.Translate(new Vector3(0, 0, 0.2f), Space.World);
        if (transform.position.z>9.5f)
        {
            Destroy(this.gameObject);
        }
    }
    //private void OnCollisionEnter(Collision collision)//is Trigger 
    //{
        
    //}

    //触发函数
    private void OnTriggerEnter(Collider o)
    {
     
        if(o.tag=="Enemy")//玩家子弹碰到敌人
        {
            Destroy(o.gameObject);
            GameObject e1 = Instantiate(Resources.Load("E1")) as GameObject;
            e1.transform.position = o.transform.position;
            Destroy(this.gameObject) ;//玩家子弹
            Destroy(e1.gameObject,2);
            //加分
            ScoreText.score += 2;//在B本里调用A脚本里的 字段
            //音效
            GameObject.Find("AudioManage").GetComponent<AudioManagerS>().Playaud(2);//在B本里调用A脚本里的 方法
        }
        if (o.tag == "EnemyButtle")//玩家子弹碰到敌人子弹
        {
            Destroy(o.gameObject);
            GameObject e2 = Instantiate(Resources.Load("E2")) as GameObject;
            e2.transform.position = o.transform.position;
            Destroy(this.gameObject);//玩家子弹
            Destroy(e2.gameObject, 2);
            ScoreText.score += 1;
            //音效
            GameObject.Find("AudioManage").GetComponent<AudioManagerS>().Playaud(3);
        }
    }
}
