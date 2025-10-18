using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 注册数据类
/// </summary>
public class RegisterData 
{
    //  支持反序列化的字典
    public SerializerDictionary<string, string> registerInfo = new SerializerDictionary<string, string>();
}
