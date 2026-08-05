using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 近战攻击策略
/// </summary>
public class MeleeB : ISpecialBehaviour
{
    public void DoAttack(RoleBase role)
    {
        role.OnAnimationTrigger("ATK");
        float damage = role.setting.atk * role.setting.atkMultiplier;
        float range = role.setting.atkRange;
        Collider[] hitColliders = Physics.OverlapSphere(role.transform.position + role.transform.forward, range);
        foreach (Collider collider in hitColliders)
        {
            if(collider.gameObject.layer==0) continue;
        }
    }


    public void DoRightButton(RoleBase role)
    {
        role.OnAnimationTrigger("DEF");
        //通过动画事件返回完美反与普通反
    }

   
}