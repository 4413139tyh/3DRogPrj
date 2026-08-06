using Cinemachine;
using System.Collections;
using System.Collections.Generic;
using System.Drawing.Printing;
using UnityEngine;

public class roleManager 
{
   
    public static roleManager instance = new roleManager();
    public static roleManager Instance => instance;
    private roleManager() { }
    public roleSetting rs = new roleSetting();
    public GameObject role;
    public void Init()
    {
    
         role = RoleFactory.SpawnRole(rs);
        Debug.Log(role.transform);
        if (role == null)
        {
            Debug.LogError("角色生成失败，SpawnRole返回null");
            return;
        }
       
            palyerControler.Instance.freeLookCam.Follow = roleManager.instance.role.transform;
        Debug.Log($"[角色初始化] timeScale={Time.timeScale}");

    }
}
    

