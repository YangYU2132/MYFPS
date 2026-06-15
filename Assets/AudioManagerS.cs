using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AudioManagerS : MonoBehaviour
{
    public AudioClip[] audioClips = new AudioClip[5];//0¡¢1¡¢2¡¢3....
    AudioSource au;

    // Start is called before the first frame update
    void Start()
    {
        au= GetComponent<AudioSource>();    
    }
    public void Playaud(int index)
    {
        au.clip = audioClips[index];
        au.Play();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
