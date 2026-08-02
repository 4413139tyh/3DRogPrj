using System.Collections.Generic;
using UnityEngine;

public class DungeonBuilder
{
    // 饿汉单例
    private static DungeonBuilder instance = new DungeonBuilder();
    public static DungeonBuilder Instance => instance;

    public Transform dungeonRootTrans;
    public Vector3 spawnOrigin = Vector3.zero;
    public float roomUnitSize = 24f;
    public int minRoomNum = 8;
    public int maxLength = 4;
    public int maxRoomNum = 20;
    public int floor =0;
    System.Random rnd= new System.Random(RandomTool.DeriveSeed(101));
    private GameObject startRoomPrefab;
    int createCount = 1;
    public int maxShopCount = 1;
    public int maxTreasureCount = 2;
    public int maxChallengeCount = 1;
    public int maxSecretCount = 2;
    public int NomalPrefbNum = 1;
    private Dictionary<string, GameObject> roomPrefabCache = new Dictionary<string, GameObject>();
    // DFS图存储
    private List<RoomBuild> roomGraph = new List<RoomBuild>();
    private HashSet<Vector2Int> occupiedGrids = new HashSet<Vector2Int>();
    // 【改动】BFS队列 → DFS栈
    private Stack<RoomBuild> dfsStack = new Stack<RoomBuild>();

    private DungeonBuilder()
    {
        startRoomPrefab = Resources.Load<GameObject>("build/start");
       
    }

    /// <summary>
    /// 主入口：DFS深度优先搜索生成地牢，强制满足最小房间数
    /// </summary>
    public void BuildCurrentFloor()
    {
        ClearDungeonData();

        // 生成起点房间
        RoomBuild startNode = SpawnRoomLogicNode(Vector2Int.zero, spawnOrigin);
     
        roomGraph.Add(startNode);
        occupiedGrids.Add(Vector2Int.zero);
        dfsStack.Push(startNode);
         createCount = 1;

        // 第一阶段：正常DFS随机拓展
        while (dfsStack.Count > 0 && createCount < maxRoomNum)
        {
            if (createCount == 1)
            {
                randomToBuild(1f);
            }
            else
                randomToBuild(0.4f);
        }

        while (createCount < minRoomNum && createCount < maxRoomNum && dfsStack.Count > 0)
        {
            randomToBuild(1f);
        }
        Debug.Log($"【DFS】地牢生成完成，总房间数：{roomGraph.Count}，最小要求：{minRoomNum}，最大限制：{maxRoomNum}");
    }
    public void randomToBuild(float prob)
    {
        RoomBuild currentNode = dfsStack.Peek();
        List<int> dirList = new List<int>() { 0, 1, 2, 3 };
        ShuffleDirectionList(dirList);
        foreach (int dir in dirList)
        {
            if (!RandomTool.getResult(prob,rnd))continue;

            Vector2Int dirOffset = GetDirOffset(dir);
            Vector2Int newGridPos = currentNode.gridPos + dirOffset;

            // 边界、重叠校验
            if (occupiedGrids.Contains(newGridPos)) continue;
            if (Mathf.Abs(newGridPos.x) > maxLength || Mathf.Abs(newGridPos.y) > maxLength)
                continue;

            Vector3 newWorldPos = new Vector3(
                newGridPos.x * roomUnitSize,
                0,
                newGridPos.y * roomUnitSize
            );

            RoomBuild newNode = SpawnRoomLogicNode(newGridPos, newWorldPos);

            currentNode.neighbors.Add(newNode);
            newNode.neighbors.Add(currentNode);
            roomGraph.Add(newNode);
            occupiedGrids.Add(newGridPos);
            dfsStack.Push(newNode);
            createCount++;
            if (createCount >= maxRoomNum) break;
        }
        currentNode = dfsStack.Pop();
    }
    /// <summary>
    /// 打乱方向列表，优化地牢随机形态
    /// </summary>
    private void ShuffleDirectionList(List<int> list)
    {
        for (int i = 0; i < list.Count; i++)
        {
            int temp = list[i];
            int randomIndex = rnd.Range(i, list.Count);
            list[i] = list[randomIndex];
            list[randomIndex] = temp;
        }
    }

    /// <summary>
    /// 生成单个房间，统一挂在地牢根物体下
    /// </summary>
    private RoomBuild SpawnRoomLogicNode(Vector2Int gridPos, Vector3 worldPos)
    {
        // 只构造数据，不再Load预制、不再Instantiate
        RoomBuild roomData = new RoomBuild(gridPos, worldPos, null);
        // 默认类型Normal
        roomData.Type = RoomType.Normal;
        return roomData;
    }
    private GameObject LoadRoomPrefab(RoomType roomType)
    {
        string path;
        int randomIndex = 1;
        if (roomType == RoomType.Normal)
        {
            // 随机 1 ~ NormalPrefabNum
            randomIndex = rnd.Next(1, NomalPrefbNum + 1);
            path = $"build/{roomType}{randomIndex}";
        }
        else
        {
            path = $"build/{roomType}1";
        }

        //缓存优化，防止重复加载
        if (roomPrefabCache.ContainsKey(path))
        {
            return roomPrefabCache[path];
        }
        GameObject prefab = Resources.Load<GameObject>(path);
        if (prefab == null)
        {
            Debug.LogError($"预制加载失败！路径: {path}");
            //兜底：尝试加载普通房间
            prefab = Resources.Load<GameObject>($"build/{RoomType.Normal}1");
        }
        roomPrefabCache[path] = prefab;
        return prefab;
    }
    public void InstantiateAllRoomObject()
    {
        foreach (RoomBuild room in roomGraph)
        {
            GameObject prefab = LoadRoomPrefab(room.Type);
            if (prefab == null) continue;

            GameObject roomObj = GameObject.Instantiate(
                prefab,
                room.worldPos,
                Quaternion.identity,
                dungeonRootTrans
            );
            roomObj.name = $"{room.Type}_{room.gridPos.x}_{room.gridPos.y}";
            room.roomTrans = roomObj.transform;
        }
    }

    /// <summary>
    /// 四向网格偏移：0上 1右 2下 3左
    /// </summary>
    private Vector2Int GetDirOffset(int dir)
    {
        return dir switch
        {
            0 => new Vector2Int(0, 1),
            1 => new Vector2Int(1, 0),
            2 => new Vector2Int(0, -1),
            3 => new Vector2Int(-1, 0),
            _ => Vector2Int.zero
        };
    }

    /// <summary>
    /// 清空所有房间与图数据
    /// </summary>
    private void ClearDungeonData()
    {
        if (dungeonRootTrans != null)
        {
            List<Transform> childList = new List<Transform>();
            foreach (Transform child in dungeonRootTrans)
                childList.Add(child);
            foreach (Transform t in childList)
                GameObject.Destroy(t.gameObject);
        }

        roomGraph.Clear();
        occupiedGrids.Clear();
        dfsStack.Clear();
        floor++;
    }
    public void RoomSet()
    {
        if (roomGraph.Count == 0)
        {
            Debug.LogError("房间列表为空，无法分配房间类型！");
            return;
        }

        //1. 起点房间固定
        RoomBuild startRoom = roomGraph[0];
        startRoom.Type = RoomType.Start;

        //2. 寻找距离起点曼哈顿距离最远房间 → Boss房
        RoomBuild bossRoom = startRoom;
        int maxDistance = 0;
        foreach (var room in roomGraph)
        {
            int dist = GetManhattanDistance(startRoom.gridPos, room.gridPos);
            if (dist > maxDistance)
            {
                maxDistance = dist;
                bossRoom = room;
            }
        }
        bossRoom.Type = RoomType.Boss;
        int shopCount = 0;
        int treasureCount = 0;
        int challengeCount = 0;
        //3. 剩下所有房间随机分配类型
        foreach (var room in roomGraph)
        {
          
            //跳过已经指定的起点、Boss
            if (room.Type == RoomType.Start || room.Type == RoomType.Boss)
                continue;

            float rand = rnd.Range(0f, 1f);
            if (rand < 0.60f)
            {
                room.Type = RoomType.Normal;
            }
            else if (rand < 0.80f)
            {
                room.Type = RoomType.Treasure;
            }
            else if (rand < 0.95f)
            {
                room.Type = RoomType.Shop;
            }
            else 
            {
                room.Type = RoomType.Challenge;
            }
            switch (room.Type)
            {
                case RoomType.Shop:
                    if (shopCount < maxShopCount)
                    {
                        room.Type = RoomType.Shop;
                        shopCount++;
                    }
                    else
                        room.Type = RoomType.Normal;
                    break;
                case RoomType.Treasure:
                    if (treasureCount < maxTreasureCount)
                    {
                        room.Type = RoomType.Treasure;
                        treasureCount++;
                    }
                    else
                        room.Type = RoomType.Normal;
                    break;
                case RoomType.Challenge:
                    if (challengeCount < maxChallengeCount)
                    {
                        room.Type = RoomType.Challenge;
                        challengeCount++;
                    }
                    else
                        room.Type = RoomType.Normal;
                    break;
                default:
                    room.Type = RoomType.Normal;
                    break;
            }
            SpawnRoomLogicNode(room.gridPos,room.worldPos);
        }
        
        Debug.Log("房间类型分配完成！");
      
    }

    /// <summary>
    /// 曼哈顿距离计算
    /// </summary>
    private int GetManhattanDistance(Vector2Int a, Vector2Int b)
    {
        return Mathf.Abs(a.x - b.x) + Mathf.Abs(a.y - b.y);
    }
    public List<RoomBuild> GetDungeonGraph()
    {
        return roomGraph;
    }
}

