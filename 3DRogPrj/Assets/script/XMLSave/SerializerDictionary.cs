using System.Collections;
using System.Collections.Generic;
using System.Xml;
using System.Xml.Schema;
using System.Xml.Serialization;
using UnityEngine;
//实现Dictionary的序列化与反序列化
public class SerializerDictionary<TKey,Tvalue> : Dictionary<TKey,Tvalue>,IXmlSerializable
{
    public XmlSchema GetSchema()
    {
        return null;
    }

    public void ReadXml(XmlReader reader)
    {
        XmlSerializer KS = new XmlSerializer(typeof(TKey));
        XmlSerializer KV = new XmlSerializer(typeof(Tvalue));
        reader.Read();
        while(reader.NodeType != XmlNodeType.EndElement)
        {
            //反序列化
            TKey key = (TKey)KS.Deserialize(reader);
            Tvalue value = (Tvalue)KV.Deserialize(reader);
            this.Add(key, value);
        }
    }

    public void WriteXml(XmlWriter writer)
    {
        //序列化
        XmlSerializer KS= new XmlSerializer(typeof(TKey));
        XmlSerializer KV = new XmlSerializer(typeof(Tvalue));
        foreach (KeyValuePair<TKey,Tvalue> kv in this)
        {
            KS.Serialize(writer, kv.Key);
            KV.Serialize(writer, kv.Value);
        }
    }

  
}
