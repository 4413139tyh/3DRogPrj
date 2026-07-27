using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public abstract class basePanel : MonoBehaviour
{
    //控制面板透明度
    private CanvasGroup canvasGroup;
    //淡入淡出速度
    private float alphaSpeed = 10;

    public bool isShow = false;
    private UnityAction hideCallBack = null;
    protected virtual void Awake()
    {
        //初始获取
        canvasGroup=this.GetComponent<CanvasGroup>();
        //未得到进行添加
        if(canvasGroup == null)
        {
            canvasGroup=this.gameObject.AddComponent<CanvasGroup>();
        }
    }
    protected virtual void Start()
    {
        Init();
    }
    /// <summary>
    /// 注册控件事件的方法 写为子类让子类必须实现
    /// </summary>
    public abstract void Init();
    /// <summary>
    /// 显示
    /// </summary>
    public virtual void showUI()
    {
        canvasGroup.alpha = 0;
        isShow = true;
    }
    /// <summary>
    /// 隐藏
    /// </summary>
    public virtual void hideUI(UnityAction callBack) 
    {
        canvasGroup.alpha = 1;
        isShow = false;
        hideCallBack = callBack;
    }
   
    void Update()
    {
        if (isShow&& canvasGroup.alpha!=1) { 
        canvasGroup.alpha += alphaSpeed*Time.deltaTime;
            if (canvasGroup.alpha >= 1) {
                canvasGroup.alpha = 1;
            }

        }
        else if (!isShow && canvasGroup.alpha != 0)
        {
            canvasGroup.alpha -= alphaSpeed * Time.deltaTime;
            if (canvasGroup.alpha <= 0)
            {
                canvasGroup.alpha = 0;
                hideCallBack?.Invoke();
            }
        }
    }
}
