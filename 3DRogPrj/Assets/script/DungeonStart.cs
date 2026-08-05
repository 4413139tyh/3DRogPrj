using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DungeonStart : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        DungeonBuilder.Instance.BuildCurrentFloor();
        DungeonBuilder.Instance.RoomSet();
        DungeonBuilder.Instance.InstantiateAllRoomObject();
        roleManager.instance.Init();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
