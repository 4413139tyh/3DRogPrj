using System.Collections;
using System.Collections.Generic;
using System.Xml.Serialization;
using UnityEngine;

public class playerSetting 
{ 
    [XmlAttribute]
    public int roleID = 1;
    [XmlAttribute]
    public int weaponID = 1;
    [XmlAttribute]
    public int talentID = 1;
    [XmlAttribute]
    public int activeItemID = 0; 
    [XmlAttribute]
    public float HP = 100.0f;
    [XmlAttribute]
    public float atk = 5.0f;
    [XmlAttribute]
    public float speed = 1.0f;
    [XmlAttribute]
    public float atkMultiplier = 1.0f;
    [XmlAttribute]
    public string modelPath = "";
    [XmlAttribute]
    public float atkRange = 5.0f;
    [XmlAttribute]
    public int lucky = 1;
    
}
