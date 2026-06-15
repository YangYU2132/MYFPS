using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyButtleMove : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
      
      transform.Translate(new Vector3(0, 0, -0.09f), Space.World);
      if (transform.position.z < -10f)
      {
      Destroy(this.gameObject);
      }
        
    }
}
