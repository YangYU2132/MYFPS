using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ItemMove : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        transform.Translate(new Vector3(0, 0, -0.05f), Space.World);
        if (transform.position.z < -10f)
        {
            Destroy(this.gameObject);
        }
    }


    // 碰撞到玩家时触发
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player")) // 假设玩家标签为"Player"
        {
            // 获取玩家的射击脚本
            PlayerShot playerShot = other.GetComponent<PlayerShot>();


            // 根据道具名字判断类型并触发效果
            switch (gameObject.name)
            {
                case "Item1(Clone)":
                    Debug.Log("获得双炮口，持续时间10秒");
                    playerShot.ActivateDoubleGun(); // 双炮口10秒
                    break;
                case "Item2(Clone)":
                    Debug.Log("获得四炮口，持续时间10秒");
                    playerShot.ActivateFourGun(); // 四炮口10秒
                    break;
                case "Item3(Clone)":
                    Debug.Log("获得无敌效果，持续时间10秒");
                    playerShot.ActivateInvincible(); // 无敌10秒
                    break;
                case "Item4(Clone)":
                    Debug.Log("恢复血量10");
                    playerShot.HealHP(); // 回血10
                    break;
            }

            // 触发效果后销毁道具
            Destroy(gameObject);
        }
    }
}
