using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LoginPanel : BasePanel<LoginPanel>
{
    //  关联的UI
    public UIInput inputUserName;
    public UIInput inputPassword;
    public UIButton btnRegister;
    public UIButton btnSure;
    public UIToggle togRemember;
    public UIToggle togAutoLogin;

    //protected override void Awake()
    //{
    //    base.Awake();
    //    Debug.Log($"LoginPanel Awake: {gameObject.GetInstanceID()}");
    //}

    //protected override void Start()
    //{
    //    base.Start();
    //    Debug.Log($"LoginPanel Start: {gameObject.GetInstanceID()}");
    //}
    protected override void Init()
    {
        //Debug.Log($"LoginPanel Init: {gameObject.GetInstanceID()}");
        #region 事件监听逻辑
        //  注册按钮
        btnRegister.onClick.Add(new EventDelegate(() =>
        {
            HideMe();
            RegisterPanel.Instance.ShowMe();
        }));

        //  确定按钮
        btnSure.onClick.Add(new EventDelegate(() =>
        {
            //  登录逻辑
            //  账号密码正确情况
            if (LoginMgr.Instance.CheckInfo(inputUserName.value, inputPassword.value))
            {
                //  记录登录用户
                //  测试用例
                LoginMgr.Instance.LoginData.userName = inputUserName.value;
                LoginMgr.Instance.LoginData.passWord = inputPassword.value;
                LoginMgr.Instance.LoginData.rememberPW = togRemember.value;
                LoginMgr.Instance.LoginData.autoLogin = togAutoLogin.value;
                LoginMgr.Instance.SaveLoginData();

                HideMe();

                //  如果玩家之前登录过,直接显示单独服务器面板
                if(LoginMgr.Instance.LoginData.frontServerID != 0)
                {
                    ServerPanel.Instance.ShowMe();
                }
                //  否则显示全部服务器面板
                else
                {
                    ChooseServerPanel.Instance.ShowMe();
                }
            }
            //  错误情况
            else
            {
                TipPanel.Instance.ChangeInfo("账号或密码错误");
                TipPanel.Instance.ShowMe();
            }
        }));

        //  记住密码
        togRemember.onChange.Add(new EventDelegate(() =>
        {
            //  记住密码逻辑

            //  如果密码没选中,自动登录不能选
            if (!togRemember.value)
            {
                togAutoLogin.value = false;
            }
        }));

        //  自动登录
        togAutoLogin.onChange.Add(new EventDelegate(() =>
        {
            //  自动登录逻辑

            //  如果自动登录选中了,密码必然被选
            if (togAutoLogin.value)
            {
                togRemember.value = true;
            }
        }));
        #endregion

        #region 初始化面板数据
        //  更新登录面板相关内容, 需要数据来进行更新
        LoginData data = LoginMgr.Instance.LoginData;

        //  更新两个Tog
        togRemember.value = data.rememberPW;
        togAutoLogin.value = data.autoLogin;

        //  账号密码
        if (data.userName != "")
        {
            inputUserName.value = data.userName;
        }
        if (data.rememberPW)
        {
            inputPassword.value = data.passWord;
        }

        //  自动登录
        if (data.autoLogin)
        {
            //  自动登录逻辑
            //  也就是和点击登录是一样的逻辑
            //  账号密码正确情况
            if (LoginMgr.Instance.CheckInfo(inputUserName.value, inputPassword.value))
            {
                //  如果玩家之前登录过,直接显示单独服务器面板
                Debug.Log(LoginMgr.Instance.LoginData.frontServerID);
                if (LoginMgr.Instance.LoginData.frontServerID != 0)
                {
                    ServerPanel.Instance.ShowMe();
                }
                //  否则显示全部服务器面板
                else
                {
                    ChooseServerPanel.Instance.ShowMe();
                }
                HideMe();
            }
            //  错误情况
            else
            {
                TipPanel.Instance.ChangeInfo("账号或密码错误");
                TipPanel.Instance.ShowMe();
            }
        }
        #endregion
    }

    //  提供给注册面板改变登录面板数据的,用于注册完后直接显示注册账号
    public void SetInfo(string userName,  string password)
    {
        inputUserName.value = userName;
        inputPassword.value = password;
    }
}
