using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 左侧按钮
/// </summary>
public class ServerItem : MonoBehaviour 
{
    //  按钮自己
    public UIButton btn;
    //  按钮信息
    public UILabel labelInfo;
    private int beginIndex;
    private int endIndex;
    private void Start()
    {
        //  按钮监听
        btn.onClick.Add(new EventDelegate(() =>
        {
            //  改变右侧内容
            //  当前服务器区间
            ChooseServerPanel.Instance.UpdatePanel(beginIndex, endIndex);
        }));
    }

    //  给外部创建该按钮并初始化时获得服务器区间
    public void InitInfo(int beginIndex, int endIndex)
    {
        //  记录按钮区间,用于后面动态改变该区间的服务器内容
        this.endIndex = endIndex;
        this.beginIndex = beginIndex;
        labelInfo.text = beginIndex + " - " + endIndex + "区";

    }
}
