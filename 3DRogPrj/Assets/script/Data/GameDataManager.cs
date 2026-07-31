using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameDataManager 
{
    private static GameDataManager instance = new GameDataManager();
    public static GameDataManager Instance => instance;
    public MusicData musicData;
    private GameDataManager()
    {
        musicData = XmlDataMgr.instance.load<MusicData>("MUsicData");
    }
    public void SaveMusicData()
    {
        XmlDataMgr.instance.save(musicData, "MUsicData");
    }
}
