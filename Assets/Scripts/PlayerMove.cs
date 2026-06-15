using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerMove : MonoBehaviour
{
    public float speed = 0.5f;
    public Sprite[]sprites=new Sprite[4];
    int index = 0;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        //通过获取键盘水平轴和垂直轴
        float h = Input.GetAxis("Horizontal");
        float v = Input.GetAxis("Vertical");
        transform.Translate(h*speed,0,v*speed,Space.World);
        if(transform.position.x<-4.4f)
        {
            transform.position=new Vector3(-4.4f,1,transform.position.z);
        }
        if(transform.position.x>4.4f)
        {
            transform.position=new Vector3(4.4f,1,transform.position.z);
        }
        if(transform.position.z<-7f)
        {
            transform.position=new Vector3(transform.position.x,1,-7);
        }
        if(transform.position.z>7f)
        {
            transform.position=new Vector3(transform.position.x,1,7);
        }
        if(Input.GetKeyDown(KeyCode.Q))
        {
            index++;
            if(index==4)
            {
                index= 0;
            }
            GetComponent<SpriteRenderer>().sprite=sprites[index];
        }
    }
}
