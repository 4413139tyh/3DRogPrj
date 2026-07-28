using System.Collections;
using System.Collections.Generic;
using System.Security.Claims;
using UnityEngine;

public class palyerControler : MonoBehaviour
{
    [Header("相机设置")]
    public Transform cameraPivot;
    public Camera mainCam;
    public float lookSensitivity = 2f;
    public float pitchMin = -30f;
    public float pitchMax = 60f;
    [Header("移动参数")]
    public float moveSpeed = 5f; //playerManager.instance.playersetting.speed;
    public float aimMoveSpeed = configManager.instance.cs.mouseSensitivity;
    public float rotateSmooth = 10f;
    public float gravity = -9.81f;

    public CharacterController _cc;
    private Animator _anim;
    private Vector3 _velocity;
    private float _yaw;    //水平旋转
    private float _pitch;  //上下俯仰
    void Awake()
    {
        _cc = GetComponent<CharacterController>();
        _anim = GetComponentInChildren<Animator>();

        //初始化相机角度
        _yaw = transform.eulerAngles.y;
        _pitch = cameraPivot.localEulerAngles.x;

        //锁定鼠标
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void FixedUpdate()
    {
        LookControl();
        MoveControl();
    }
    #region 视角旋转
    void LookControl()
    {
        float mouseX = Input.GetAxis("Mouse X") * lookSensitivity;
        float mouseY = Input.GetAxis("Mouse Y") * lookSensitivity;

        _yaw += mouseX;
        _pitch -= mouseY;
        //限制上下视角
        _pitch = Mathf.Clamp(_pitch, pitchMin, pitchMax);

        //角色水平旋转
        transform.rotation = Quaternion.Euler(0, _yaw, 0);
        //支点上下俯仰
        cameraPivot.localRotation = Quaternion.Euler(_pitch, _yaw, 0);

    }
    #endregion
    #region 移动逻辑
    void MoveControl()
    {
        float h = Input.GetAxisRaw("Horizontal");
        float v = Input.GetAxisRaw("Vertical");

        //获取相机正方向，剔除Y轴，保证在地面移动
        Vector3 camForward = mainCam.transform.forward;
        Vector3 camRight = mainCam.transform.right;
        camForward.y = 0;
        camRight.y = 0;
        camForward.Normalize();
        camRight.Normalize();

        Vector3 moveDir = (camForward * v + camRight * h).normalized;
        float speed =  moveSpeed;
        this.transform.position+= moveDir*speed*Time.deltaTime;
        cameraPivot.position = cameraPivot.position = transform.position
                             + transform.right * 0.5f+ transform.up * 2f- transform.forward * 2f; ;
    }
    #endregion
    #region 重力
    void ApplyGravity()
    {
        if (_cc.isGrounded && _velocity.y < 0)
        {
            _velocity.y = -2f;
        }
        _velocity.y += gravity * Time.deltaTime;
        _cc.Move(_velocity * Time.deltaTime);
    }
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
