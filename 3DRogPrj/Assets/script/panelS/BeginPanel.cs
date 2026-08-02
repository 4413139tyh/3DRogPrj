using System.Collections;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.UI;

public class BeginPanel : basePanel
{
    public Button btnStart;
    public Button btnSetting;
    public Button btnAbout;
    public Button btnQuit;

    public override void Init()
    {
        btnStart.onClick.AddListener(async () =>
        {
            UIManager.Instance.hidePanel<BeginPanel>();
            cameraC.Instance.director.Stop();
            cameraC.Instance.isRewinding = false;
            cameraC.Instance.director.Play();
            
        });
        btnSetting.onClick.AddListener(() =>
        {
            UIManager.Instance.showPanel<SettingPanel>();
        });
        btnAbout.onClick.AddListener(() =>
        {
            UIManager.Instance.showPanel<AboutPanel>();
        });
        btnQuit.onClick.AddListener(() =>
        {
            Application.Quit();
        });
    }
    public void showChoosePanel()
    {

            UIManager.Instance.showPanel<ChoosePanel>();
    }
}
