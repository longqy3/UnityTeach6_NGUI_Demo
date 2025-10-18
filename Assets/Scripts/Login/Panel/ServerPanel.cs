using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ServerPanel : BasePanel<ServerPanel>
{
    public UILabel labInfo;
    public UIButton btnChange;
    public UIButton btnBegin;
    public UIButton btnBack;

    protected override void Init()
    {
        //  显示所有服务器信息
        btnChange.onClick.Add(new EventDelegate(() =>
        {
            ChooseServerPanel.Instance.ShowMe();
            HideMe();
        }));
        //  进入游戏
        btnBegin.onClick.Add(new EventDelegate(() =>
        {
            //  进入前再保存一次登录信息,用于下次记录
            LoginMgr.Instance.SaveLoginData();

            SceneManager.LoadScene("GameScene");
        }));
        //  返回键
        btnBack.onClick.Add(new EventDelegate(() =>
        {
            HideMe();
            LoginPanel.Instance.ShowMe();
        }));

        HideMe();
    }

    public override void ShowMe()
    {
        base.ShowMe();

        //  改变服务器显示信息
        int id = LoginMgr.Instance.LoginData.frontServerID;
        Server info = LoginMgr.Instance.ServerInfo.serverDic[id];
        labInfo.text = info.id + "区  " + info.name;
    }
}
