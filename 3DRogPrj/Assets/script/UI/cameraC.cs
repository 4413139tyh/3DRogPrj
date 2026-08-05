using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Playables;

public class cameraC : MonoBehaviour
{
    private static cameraC instance;
    public static cameraC Instance => instance;
    public PlayableDirector director;
    public bool isRewinding = false;
    void Start()
    {
        instance = this;
        director = this.GetComponent<PlayableDirector>();
    }
   
    void Update()
    {
         // 执行倒播逻辑
        if (isRewinding)
        {
           
            director.time -= Time.deltaTime*2;
            director.Evaluate(); // 强制刷新画面

            if (director.time <= 0)
            {
                isRewinding = false;
                director.Stop();
                
            }
        }
    }

}
