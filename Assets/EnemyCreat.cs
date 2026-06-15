using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 生成敌人
/// </summary>

public class EnemyCreat : MonoBehaviour
{
    float t = 0;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
       t+= Time.deltaTime;
        if(t>Random.Range(0.5f,1))
        {
            t = 0;
            GameObject enemy=Instantiate(Resources.Load("Enemy"+Random.Range(1,4)))as GameObject;//取左边不取右边1，2，3
            enemy.transform.position = new Vector3(Random.Range(-3.5f,3.5f),1,10);
        }
    }
}
