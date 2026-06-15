using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 生成敌人
/// </summary>

public class ItemManager : MonoBehaviour
{
    float t = 0;

    // Start is called before the first frame update
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        t += Time.deltaTime;
        if (t > Random.Range(2f, 3))//每隔一段随机时间（2到3秒之间）生成一个道具
        {
            t = 0;
            GameObject enemy = Instantiate(Resources.Load("Item" + Random.Range(1, 5))) as GameObject;//取左边不取右边1，2，3,4
            enemy.transform.position = new Vector3(Random.Range(-3.5f, 3.5f), 1, 10);
        }
    }
}
