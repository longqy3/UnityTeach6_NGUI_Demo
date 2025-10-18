using System.Collections;
using System.Collections.Generic;
using System.Xml.Serialization;
using UnityEngine;

/// <summary>
/// 服务器相关数据
/// </summary>
public class ServerInfo 
{
    public SerializerDictionary<int, Server> serverDic = new SerializerDictionary<int, Server>();
}

/// <summary>
/// 单个服务器数据
/// </summary>
public class Server
{
    //  id
    [XmlAttribute]
    public int id;
    //  名字
    [XmlAttribute]
    public string name;
    //  状态
    [XmlAttribute]
    public int state;
    //  是否是新服
    [XmlAttribute]
    public bool isNew;
}