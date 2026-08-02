using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameDataManager 
{
    private static GameDataManager instance = new GameDataManager();
    public static GameDataManager Instance => instance;
    
    public configSetting configsetting;
    private GameDataManager()
    {
        configsetting = XmlDataMgr.instance.load<configSetting>("configSetting");
    }
    public void SaveSettingData()
    {
        XmlDataMgr.instance.save(configsetting, "configSetting");
    }
}
