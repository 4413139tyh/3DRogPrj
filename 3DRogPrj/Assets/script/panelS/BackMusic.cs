using UnityEngine;

public class BackMusic : MonoBehaviour
{
    private static BackMusic _instance;
    public static BackMusic Instance => _instance;

    private AudioSource BackSource;

    private void Awake()
    {
        if (_instance == null)
        {
            _instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
        // Awake里面拿组件，不要放到init
        BackSource = GetComponent<AudioSource>();
    }

    public void Init()
    {
        // 判空保护，防止AudioSource没挂上
        if (BackSource == null)
        {
            Debug.LogError("BackMusic物体上缺少AudioSource组件！");
            return;
        }
        configSetting data = GameDataManager.Instance.configsetting;
        musicIsOpen(data.musicOpen);
        changeValue(data.musicNum);
    }

    public void musicIsOpen(bool ISOpen)
    {
        if (BackSource != null)
            BackSource.mute = !ISOpen;
    }

    public void changeValue(float value)
    {
        if (BackSource != null)
            BackSource.volume = value;
    }
}