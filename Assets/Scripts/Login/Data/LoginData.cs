using System.Collections;
using System.Collections.Generic;
using UnityEngine;

//  要序列化的数据不能继承MonoBehaviour!!!
public class LoginData
{
    //  用户名
    public string userName;
    //  密码
    public string passWord;
    //  上一次登录的服务器ID
    public int frontServerID;
    //  是否记住密码
    public bool rememberPW;
    //  是否自动登录
    public bool autoLogin;
}
