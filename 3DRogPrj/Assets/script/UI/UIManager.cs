using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UIManager
{ 
    private static UIManager instance=new UIManager();
    public static UIManager Instance=> instance;
    private Transform canvaTrans;
    private UIManager()
    {
        GameObject canvas = GameObject.Instantiate(Resources.Load<GameObject>("UI/Canvas"));
        canvaTrans = canvas.transform;
        //过场景不删，保证唯一
        GameObject.DontDestroyOnLoad(canvas);
    }
    /// <summary>
    /// 用于存储 每显示一个存一个 隐藏时获取对应面板进行隐藏
    /// </summary>
    private Dictionary<string,basePanel> paneDic = new Dictionary<string,basePanel>();
    /// <summary>
    /// 通过限制继承basePanel类的泛型来得到名字来动态创建
    /// </summary>
    /// <typeparam name="T">泛型名与预设体名字一样</typeparam>
    /// <returns></returns>
    public T showPanel<T>() where T : basePanel
    {
        string panelName=typeof(T).Name;
        GameObject panelObj = GameObject.Instantiate(Resources.Load<GameObject>("UI/" + panelName));
        //将对象放在Canvas下
        panelObj.transform.SetParent(canvaTrans,false);
        T panel = panelObj.GetComponent<T>();
        if(!paneDic.ContainsKey(panelName))
        {
           paneDic.Add(panelName, panel);
        }
        panel.showUI();
        return panel;
    }
    /// <summary>
    /// 隐藏
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="isFade">决定是否淡出完毕后删除</param>
    public void hidePanel<T>(bool isFade = true) where T : basePanel
    {
        string panelName = typeof(T).Name;
        Debug.Log($"hidePanel: {panelName}, isFade: {isFade}");
        if (paneDic.ContainsKey(panelName))
        {
            if (isFade)
            {
                paneDic[panelName].hideUI(() =>
                {
                    Debug.Log($"hideUI callback: {panelName}");
                });
            }
            GameObject.Destroy(paneDic[panelName].gameObject);
            paneDic.Remove(panelName);
        }
    }

    public T GetPanel<T>() where T : basePanel
    {
        string panelName = typeof(T).Name;
        if (paneDic.ContainsKey(panelName))
            return paneDic[panelName] as T;
        return null;    
    }
}
