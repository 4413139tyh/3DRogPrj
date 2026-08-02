using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class AboutPanel : basePanel
{
    public Button close;
    public override void Init()
    {
        
        close.onClick.AddListener(() =>
        {
           
            UIManager.Instance.hidePanel<AboutPanel>();
        });
    }

    
}
