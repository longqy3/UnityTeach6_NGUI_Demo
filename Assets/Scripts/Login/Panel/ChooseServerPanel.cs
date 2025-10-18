using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ChooseServerPanel : BasePanel<ChooseServerPanel>
{
    //  左右两个滚动视图的位置信息, 主要用来在下面创建子对象
    public Transform svLeft;
    public Transform svRight;

    //  上次登录的服务器信息
    public UILabel labName;
    public UISprite sprState;

    //  当前选择的服务器区间名字
    public UILabel labNowServer;

    //  记录上一次的区间服务器
    private List<GameObject> itemList = new List<GameObject>();
    protected override void Init()
    {
        //  初始化左侧按钮,只会初始化一次且不会变动的
        //  这里就是拿XMl里的数据
        ServerInfo info = LoginMgr.Instance.ServerInfo;
        int num = info.serverDic.Count / 5 + 1;
        for (int i = 0; i < num; i++)
        {
            //  创建按钮
            GameObject item = Instantiate(Resources.Load<GameObject>("UI/BtnServer"));
            if (item == null)
            {
                Debug.Log("没有item!!!");
            }
            item.transform.SetParent(svLeft, false);
            item.transform.localPosition = new Vector3(-70, 65, 0) + new Vector3(0, -65 * i, 0);
            //  新创建对象的服务器脚本
            ServerItem serverItem = item.GetComponent<ServerItem>();
            //  得到当前按钮的服务器区间
            int beginIndex = 5 * i + 1;
            int endIndex = 5 * (i + 1);
            //  判断最大值有没有超过字典长度
            if(endIndex > info.serverDic.Count)
            {
                endIndex = info.serverDic.Count;
            }
            serverItem.InitInfo(beginIndex, endIndex);
        }

        HideMe();
    }

    public void UpdatePanel(int beginIndex,  int endIndex)
    {
        labNowServer.text = "服务器" + beginIndex + " — " + endIndex;

        //  右侧下面变化的服务器
        //  先删除
        for (int i = 0; i < itemList.Count; i++)
        {
            //  删除依附的对象
            Destroy(itemList[i].gameObject);
        }
        //  然后清空
        itemList.Clear();

        //  读取新的
        Server nowInfo;
        for (int i = beginIndex; i <= endIndex; i++)
        {
            //  获取单个服务器数据
            nowInfo = LoginMgr.Instance.ServerInfo.serverDic[i];

            //  创建该服务器按钮
            GameObject serverItem = Instantiate(Resources.Load<GameObject>("UI/BtnChooseServer"));
            //  这个参数是true的话,位置坐标感觉是一样的,但显示结果差别很大,查了也还没弄懂
            serverItem.transform.SetParent(svRight,false);
            serverItem.transform.localPosition = new Vector3(0, 15, 0) + 
                                                 new Vector3(300 * ((i - 1) % 5 % 2), -80 * ((i - 1) % 5 / 2), 0);
            //  改变按钮的信息
            ServerChooseItem itemInfo = serverItem.GetComponent<ServerChooseItem>();
            itemInfo.InitInfo(nowInfo);

            //  添加到List上
            itemList.Add(serverItem);
        }
    }

    public override void ShowMe()
    {
        base.ShowMe();

        //  初始化上次登录的信息以及一开始右侧显示的信息
        //  上次没有信息
        if(LoginMgr.Instance.LoginData.frontServerID == 0)
        {
            labName.text = "无";
            sprState.gameObject.SetActive(false);
        }
        //  上次有信息
        else
        {
            Server info = LoginMgr.Instance.ServerInfo.serverDic[LoginMgr.Instance.LoginData.frontServerID];
            labName.text = info.id + " 区 " + info.name;
            sprState.gameObject.SetActive(true);
            switch (info.state)
            {
                case 0:
                    sprState.gameObject.SetActive(false);
                    break;
                case 1:
                    sprState.spriteName = "ui_DL_liuchang_01";
                    break;
                case 2:
                    sprState.spriteName = "ui_DL_fanhua_01";
                    break;
                case 3:
                    sprState.spriteName = "ui_DL_huobao_01";
                    break;
                case 4:
                    sprState.spriteName = "ui_DL_weihu_01";
                    break;
            }
        }
        //  默认读1-5区显示在右边,如果没有则取最大服务器数量
        UpdatePanel(1, 5 > LoginMgr.Instance.ServerInfo.serverDic.Count ? LoginMgr.Instance.ServerInfo.serverDic.Count : 5);
    }




    //  他妈的没删Start()方法导致一直没调用出来,搞半天
}
