using System;
using System.Collections;
using System.Collections.Generic;
using System.Xml.Serialization;
using UnityEngine;

public class configSetting 
{
   
    [XmlAttribute]
    public float mouseSensitivity = 1.0f;
    [XmlAttribute]
    public float voiceprc = 1.0f;
}
