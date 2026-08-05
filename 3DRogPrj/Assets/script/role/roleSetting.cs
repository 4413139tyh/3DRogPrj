using System;
using System.Collections;
using System.Collections.Generic;
using System.Xml.Serialization;
using Unity.VisualScripting;
using UnityEngine;


public class roleSetting 
{
    [XmlAttribute]
    public int roleID = 1;
    [XmlAttribute]
    public int talentID = 1;
    [XmlAttribute]
    public int activeItemID = 0;
    [XmlAttribute]
    public float HP = 100.0f;
    [XmlAttribute]
    public float DEF = 100.0f;
    [XmlAttribute]
    public float atk = 5.0f;
    [XmlAttribute]
    public float speed = 1.0f;
    [XmlAttribute]
    public float atkMultiplier = 1.0f;
    [XmlAttribute]
    public string modelPath = "";
    [XmlAttribute]
    public string name = "";
    [XmlAttribute]
    public float atkRange = 5.0f;
    [XmlAttribute]
    public int lucky = 1;
    [XmlAttribute]
    public AttackType attackType = AttackType.Melee;
    [XmlAttribute]
    public int buttonNum = 0;
}
public enum AttackType
{
    [XmlEnum("Melee")]
    Melee,
    [XmlEnum("Shoot")]
    Shoot,
    [XmlEnum("Magic")]
    Magic
}
public interface ISpecialBehaviour
{
    /// <summary>
    /// 执行攻击
    /// </summary>
    /// <param name="role">角色本体，用来拿位置、伤害、射程等数据</param>
    void DoAttack(RoleBase role);
    void DoRightButton(RoleBase role);
}
[XmlRoot("roleTable")]
public class roleTable
{
    [XmlArray("roleSettings")]
    [XmlArrayItem("roleSetting")]
    public roleSetting[] roleSettings;
}