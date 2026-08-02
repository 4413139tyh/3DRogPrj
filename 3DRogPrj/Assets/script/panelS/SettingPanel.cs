using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SettingPanel : basePanel

{
    public Toggle Music;
    public Toggle Voice;
    public Slider musicNum;
    public Slider voiceNum;
    public Slider mouseSpeed;
    public TMP_InputField mouseSpeedNum;
    public Button close;

    public override void Init()
    {
        configSetting data = GameDataManager.Instance.configsetting;
        Music.isOn=data.musicOpen;
        Voice.isOn = data.voiceOpen;
        musicNum.value= data.musicNum;
        voiceNum.value= data.voiceNum;
        mouseSpeed.value=data.mouseSensitivity;
        mouseSpeedNum.text =data.mouseSensitivity.ToString("F2");
        close.onClick.AddListener(() =>
        {
            GameDataManager.Instance.SaveSettingData();
            UIManager.Instance.hidePanel<SettingPanel>();
        });
        Music.onValueChanged.AddListener((v) => 
        {
            BackMusic.Instance.musicIsOpen(v);
            GameDataManager.Instance.configsetting.musicOpen = v;
        });
        Voice.onValueChanged.AddListener((v) =>
        {
            GameDataManager.Instance.configsetting.voiceOpen = v;
        });
        musicNum.onValueChanged.AddListener((v) =>
        {
            BackMusic.Instance.changeValue(v);
            GameDataManager.Instance.configsetting.musicNum = v;
        });
        voiceNum.onValueChanged.AddListener((v) =>
        {
            GameDataManager.Instance.configsetting.voiceNum = v;
        });
        mouseSpeed.onValueChanged.AddListener((v) =>
        {
            palyerControler.Instance.mouseSensitivity = v;
            mouseSpeedNum.text = v.ToString("F2");
            GameDataManager.Instance.configsetting.mouseSensitivity = v;

        });
        mouseSpeedNum.onEndEdit.AddListener((v) => 
        {
            if (float.TryParse(v, out float value))
            {
                value = Mathf.Clamp(value, 0f, 1f);
                mouseSpeed.value = value;
                palyerControler.Instance.mouseSensitivity = value;
                GameDataManager.Instance.configsetting.mouseSensitivity = value;
            }
            else 
            {
                mouseSpeedNum.text = data.mouseSensitivity.ToString("F2");
            }
        });
    }
}
