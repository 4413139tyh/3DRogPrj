using System.Collections;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.UI;

public class ChoosePanel : basePanel
{
    public Button back;
    public override void Init()
    {
        back.onClick.AddListener(async () =>
        {
            UIManager.Instance.hidePanel<ChoosePanel>();
            cameraC.Instance.isRewinding=true;
            await Task.Delay(1000);
            UIManager.Instance.showPanel<BeginPanel>();
        });
    }
    
    
}
