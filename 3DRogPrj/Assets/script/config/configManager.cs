using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class configManager 
{
    public static configManager instance = new configManager();
    public static configManager Instance => instance;
    private configManager() { }

    public configSetting cs = new configSetting();
    public void loadconfig()
    {
        cs = (configSetting)XmlDataMgr.instance.load(typeof(configSetting), "ConfigSettings");
    }
    public void saveconfig()
    {
        XmlDataMgr.instance.save(typeof(configSetting), "ConfigSettings");
    }
}
