using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Cell
{
    //单元格类型
    public enum Type
    {
        Invalid,
        Empty,
        Mine,
        Number
    }

    //单元格位置
    public Vector3Int position;

    public Type type;
    public int number;

    //单元格是否显示
    public bool revealed;
    //单元格是否被用户标记
    public bool flagged;
    //炸弹时点击发生爆炸
    public bool exploded;
}
