using Cinemachine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public static class RoleFactory
{
    
    public static GameObject SpawnRole(roleSetting setting)
    {
        GameObject prefab = Resources.Load<GameObject>(setting.modelPath);
        Debug.Log("!!!!!!!!!!!!!!!" + prefab.name);
      
        Transform rolePoint = GameObject.Find("StartPoint").transform;
        Debug.Log(rolePoint.up+rolePoint.right);
        GameObject roleGo = GameObject.Instantiate(prefab, rolePoint.position, rolePoint.rotation, rolePoint);
        // 只挂载唯一角色脚本
        RoleBase role = roleGo.AddComponent<RoleBase>();
        role.setting = setting;
        
        role.init();
        // 根据xml的AttackType，实例化对应的攻击策略
        switch (setting.attackType)
        {
            case AttackType.Melee:
                role.attackBehaviour = new MeleeB();
                break;
            case AttackType.Shoot:
                role.attackBehaviour = new ShootAttack();
                break;
            case AttackType.Magic:
                role.attackBehaviour = new MagicAttack();
                break;
            default:
                Debug.LogError($"未实现的攻击类型:{setting.attackType}");
                break;
        }
        Debug.Log(roleGo.transform);
        return roleGo;
    }
}
