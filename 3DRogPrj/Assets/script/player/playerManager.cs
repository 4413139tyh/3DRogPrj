using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class playerManager 
{
    public static playerManager instance = new playerManager();
    public static playerManager Instance => instance;
    private playerManager() { }
    public roleSetting playersetting =new roleSetting();
    
    public void loadRoleSetting(int id)
    {
        playersetting = roleManager.instance.rs[id];
    }
}
