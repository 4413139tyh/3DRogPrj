using UnityEngine;

public class RoleBase : MonoBehaviour
{
    public roleSetting setting;
    public ISpecialBehaviour attackBehaviour;
    public Rigidbody rb;
    public float curHP;
    public float damage;
    
    public  void init()
    {
       rb= GetComponent<Rigidbody>();
        curHP = setting.HP;
        damage = setting.atk * setting.atkMultiplier;
    }
    private void FixedUpdate()
    {
    if(palyerControler.Instance.moves.sqrMagnitude > 0)
    MoveControl();
    }
    void MoveControl()
    {
        rb.velocity = palyerControler.Instance.moves * setting.speed;
    }
    public void Attack()
    {
        if (attackBehaviour == null)
        {
            Debug.LogWarning("攻击策略为空！");
            return;
        }
        attackBehaviour.DoAttack(this);
    }

    #region 角色通用逻辑
    public virtual void TakeDamage(float damage)
    {
        curHP -= damage;
        if (curHP <= 0) Die();
    }

    protected virtual void Die()
    {
        GetComponent<Animator>().SetTrigger("Died");
    }

    /// <summary>
    /// 策略回调角色播放动画，策略类不能直接操作动画组件，通过回调解耦
    /// </summary>
    public void OnAnimationTrigger(string tiggerName)
    {
         GetComponent<Animator>().SetTrigger(tiggerName);
    }
    #endregion
}

