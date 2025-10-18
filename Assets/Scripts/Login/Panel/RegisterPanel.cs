using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RegisterPanel : BasePanel<RegisterPanel>
{
    public UIInput inputUserName;
    public UIInput inputPassword;
    public UIButton btnClose;
    public UIButton btnSure;
    protected override void Init()
    {
        //  取消按钮
        btnClose.onClick.Add(new EventDelegate(() =>
        {
            HideMe();
            LoginPanel.Instance.ShowMe();
        }));

        //  确定按钮
        btnSure.onClick.Add(new EventDelegate(() =>
        {
            //  判断注册逻辑
            if (inputUserName.value.Length <= 6 ||  inputPassword.value.Length <= 6)
            {
                TipPanel.Instance.ChangeInfo("账号和密码都必须大于6位");
                TipPanel.Instance.ShowMe();
                return;
            }

            //  判断用户名是否存在,逻辑直接写在LoginMgr下了
            //  注册成功
            if(LoginMgr.Instance.RegisterUser(inputUserName.value, inputPassword.value))
            {
                //  清空上一次的信息
                LoginMgr.Instance.ClearLoginData();
                //  直接显示这次注册的信息到登录面板上,方便玩家不需要再输一次
                LoginPanel.Instance.SetInfo(inputUserName.value, inputPassword.value);

                HideMe();
                LoginPanel.Instance.ShowMe();
            }
            //  注册失败
            else
            {
                TipPanel.Instance.ChangeInfo("该用户名已存在");
                TipPanel.Instance.ShowMe();
            }


        }));

        HideMe();
    }

    public override void ShowMe()
    {
        base.ShowMe();
        inputUserName.value = "";
        inputPassword.value = "";
    }
}
