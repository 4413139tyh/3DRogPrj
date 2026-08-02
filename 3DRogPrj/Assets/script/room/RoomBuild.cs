using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RoomBuild:MonoBehaviour
{
    // 网格坐标（房间在逻辑网格的位置）
    public Vector2Int gridPos;
    // 实际世界生成坐标
    public Vector3 worldPos;
    // 房间实体Transform
    public Transform roomTrans;
    // 四向是否允许拓展新房间（上下左右）
    public bool[] canExpand = new bool[4]; // 0上 1右 2下 3左
    // 相邻连通房间（图的边）
    public List<RoomBuild> neighbors = new List<RoomBuild>();
    public RoomType Type{  set;get; }
    public RoomBuild(Vector2Int grid, Vector3 world, Transform trans)
    {
        gridPos = grid;
        worldPos = world;
        roomTrans = trans;
    } 
    
}
public enum RoomType
    {
        Start,       //出生房
        Normal,      //普通战斗
        Shop,        //商店
        Treasure,    //宝箱房
        Challenge,   //挑战房
        Boss,        //Boss房
        Secret       //隐藏房
    }