using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Xml.Serialization;
using UnityEngine;

public class XmlDataMgr 
{
    private static XmlDataMgr instance = new XmlDataMgr();
    public static XmlDataMgr Instance => instance;

    private XmlDataMgr() { }

    public void SaveData(object data, string fileName)
    {
        //  1.得到存储路径
        string path = Application.persistentDataPath + "/" + fileName + ".xml";
        //  2.存储文件
        using(StreamWriter sw = new StreamWriter(path))
        {
            //  3.序列化
            XmlSerializer s = new XmlSerializer(data.GetType());
            s.Serialize(sw, data);
        }
    }

    public object LoadData(Type type, string fileName)
    {
        //  1.首先判断文件是否存在
        string path = Application.persistentDataPath + "/" + fileName + ".xml";
        //Debug.Log(path);
        if (!File.Exists(path))
        {
            path = Application.streamingAssetsPath + "/" + fileName + ".xml";
            if(!File.Exists(path))
            {
                return Activator.CreateInstance(type);
            }
        }

        //  2.存在就读取
        using(StreamReader sr = new StreamReader(path))
        {
            //  3.反序列化
            XmlSerializer s = new XmlSerializer(type);
            return s.Deserialize(sr);
        }
    }
}
