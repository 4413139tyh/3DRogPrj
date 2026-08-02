using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BackMusic : MonoBehaviour
{
    
    private static BackMusic instance;
    public static BackMusic Instance=>  instance;
    private AudioSource BackSource;
    void Start()
    {
        instance = this;
        BackSource=this.GetComponent<AudioSource>();
        configSetting data = GameDataManager.Instance.configsetting;
        musicIsOpen(data.musicOpen);
        changeValue(data.musicNum);
    }
    public void musicIsOpen(bool ISOpen)
    {
        BackSource.mute = !ISOpen;
    }
    public void changeValue(float value)
    {
        BackSource.volume=value;
    }
    
}
