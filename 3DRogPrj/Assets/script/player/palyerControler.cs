using Cinemachine;
using System.Collections;
using System.Collections.Generic;
using System.Security.Claims;
using UnityEngine;

public class palyerControler : MonoBehaviour
{
    public static palyerControler Instance { get; private set; }
   
    public RoleInputSystem InS;
    public CinemachineFreeLook freeLookCam;
    public Vector2 moves;
    public Vector3 moveD;
    public int id;
    public bool isFire;
    public bool isRush;
    public bool isReload;
    public bool isRM;
    [Header("相机设置")]
    public float mouseSensitivity = 1f;
    public float pitchMin = -30f;
    public float pitchMax = 60f;
    [Header("移动参数")]
    public float moveSpeed = 5f; //playerManager.instance.playersetting.speed;
    public float aimMoveSpeed = GameDataManager.Instance.configsetting.mouseSensitivity;
    void Awake()
    {

        // 标准MonoBehaviour单例，由Unity挂载组件自动赋值
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
        InS = new RoleInputSystem();
    }    
        void init(GameObject RoleIsPlay)
        {
           
            //锁定鼠标
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }
    

    private void OnEnable()
    {
        InS.Enable();

    }
    private void OnDisable()
    {
        InS.Disable();
    }
    void Update()
    {
        getInput();
    }
    public void getInput()
    {
        moves=InS.Player.Move.ReadValue<Vector2>().normalized;
        moveD=new Vector3(moves.x,0,moves.y);
    }
    #region 移动逻辑
   
    #endregion

    //ESC释放鼠标
    void LateUpdate()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
    }
}
