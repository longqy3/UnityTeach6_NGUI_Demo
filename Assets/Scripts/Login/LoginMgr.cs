using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LoginMgr
{
    private static LoginMgr instance = new LoginMgr();
    public static LoginMgr Instance => instance;
    //  登录面板记录的玩家数据,为了安全只能得不能改
    private LoginData loginData;
    public LoginData LoginData => loginData;

    //  所有玩家的注册数据
    private RegisterData registerData;
    public RegisterData RegisterData => registerData;

    //  服务器数据,从xml文件里得
    private ServerInfo serverInfo;
    public ServerInfo ServerInfo => serverInfo;

    private LoginMgr()
    {
        //  用XmlMgr的方法读取xml文件数据,登录数据,(好像)主要是用于记住密码, 记录上次选择服务器的数据
        loginData = XmlDataMgr.Instance.LoadData(typeof(LoginData), "LoginData") as LoginData;
        //  注册数据
        registerData = XmlDataMgr.Instance.LoadData(typeof(RegisterData), "RegisterData") as RegisterData;
        //  服务器数据
        serverInfo = XmlDataMgr.Instance.LoadData(typeof(ServerInfo), "ServerInfo") as ServerInfo;

    }


    //  登录时检查账号是否正确
    public bool CheckInfo(string username, string password)
    {
        if (RegisterData.registerInfo.ContainsKey(username))
        {
            if (RegisterData.registerInfo[username] == password)
            {
                return true;
            }
        }
        return false;
    }

    //  提供给外部使用的判断用户是否存在的方法
    public bool RegisterUser(string username, string password)
    {
        //  已有用户
        if (registerData.registerInfo.ContainsKey(username))
        {
            return false;
        }
        //  没有该用户
        else
        {
            registerData.registerInfo.Add(username, password);
            SaveRegisterData();
            return true;
        }
    }

    public void SaveRegisterData()
    {
        XmlDataMgr.Instance.SaveData(registerData, "RegisterData");
    }

    //  保持登录数据是用来?
    public void SaveLoginData()
    {
        XmlDataMgr.Instance.SaveData(loginData, "LoginData");
    }

    //  注册成功后需要清空上一次登录的信息
    public void ClearLoginData()
    {
        loginData.frontServerID = 0;
    }
}
