using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class roleManager 
{
    public static roleManager instance = new roleManager();
    public static roleManager Instance => instance;
    private roleManager() { }
    public roleSetting[] rs = new roleSetting[0];

    public void loadRoles()
    {
        rs = (roleSetting[])XmlDataMgr.Instance.load(typeof(roleSetting[]), "roleTable");
    }
}
