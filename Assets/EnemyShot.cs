using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class EnemyShot : MonoBehaviour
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
        if (t > 0.3f)
        {
            t = 0;
            for (int i = 0;i<4;i++)
            {
                if(this.gameObject.name.Contains(""+i))
                {
                    GameObject obj = Instantiate(Resources.Load("Enemy Buttle" + i)) as GameObject;  //高级
                    obj.transform.position=transform.GetChild(0).position;  //从0开始 //高级
                }
            }
        }
    }
}
