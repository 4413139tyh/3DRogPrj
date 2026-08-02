using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Main : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
       // UIManager.Instance.showPanel<BeginPanel>();
        DungeonBuilder.Instance.BuildCurrentFloor();
        DungeonBuilder.Instance.RoomSet();
        DungeonBuilder.Instance.InstantiateAllRoomObject();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
