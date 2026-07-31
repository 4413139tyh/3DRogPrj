using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Xml.Serialization;
using UnityEngine;

public class XmlDataMgr 
{
    /// <summary>
    /// 保存数据到xml文件 一参数是数据 二参数是文件名
    /// </summary>
   public static XmlDataMgr instance=new XmlDataMgr();
    public static XmlDataMgr Instance=>instance;
    private XmlDataMgr() { }
    public void save(object data,string fileName)
    {
        string path=Application.persistentDataPath+"/"+fileName+".xml";
        using(StreamWriter sw=new StreamWriter(path))
        {
            XmlSerializer s=new XmlSerializer(data.GetType());
            s.Serialize(sw,data);
        }
    }
    public T load<T>( string fileName)
    {
        string path = Application.persistentDataPath + "/" + fileName + ".xml";
        //先查找可读可写文件夹
        if (!File.Exists(path))
        {
            //第一次启动可能放在streamingAssetsPath路径下
            path = Application.streamingAssetsPath + "/" + fileName + ".xml";
            if (!File.Exists(path))
            {
                //当两个文件夹都不存在 直接new个默认值的新对象
                return (T)Activator.CreateInstance(typeof(T));
            }
        }
        using (StreamReader sr = new StreamReader(path)) {
                XmlSerializer s = new XmlSerializer(typeof(T));
               return  (T)s.Deserialize(sr); 
        }
        
       
    }
}
