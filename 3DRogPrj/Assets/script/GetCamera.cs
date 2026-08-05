using Cinemachine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public  class GetCamera : MonoBehaviour
{
    private static GetCamera _instance;
    public static GetCamera Instance
    {
        get
        {
            if (_instance == null)
            {
                _instance = new GetCamera();
            }
            return _instance;
        }
    }
    public CinemachineFreeLook freeLookCam;
    public void following()
    {
        freeLookCam.Follow = roleManager.instance.role.transform;
    }
}
