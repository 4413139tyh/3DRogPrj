using System.Collections;
using System.Collections.Generic;
using System.Drawing.Printing;
using UnityEngine;

public class GameDataManager 
{
    private static GameDataManager _instance;
    public static GameDataManager Instance
    {
        get
        {
            if (_instance == null)
            {
                _instance = new GameDataManager();
            }
            return _instance;
        }
    }

    public configSetting configsetting;
   
       
    
    public roleTable rolesTable;
    private GameDataManager()
    {
        

    }
    public void init()
    {
        configsetting = XmlDataMgr.instance.load<configSetting>("configSetting");
        rolesTable = XmlDataMgr.Instance.load<roleTable>("roleSetting");
    }
    public void SaveSettingData()
    {
        XmlDataMgr.instance.save(configsetting, "configSetting");
    }
   

}
