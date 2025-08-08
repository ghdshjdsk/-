using System.Collections;
using System.Collections.Generic;
using System.Runtime.InteropServices.WindowsRuntime;
using UnityEngine;
using UnityEngine.Tilemaps;

public class Borad : MonoBehaviour
{
    //用来获取tilemap
    public Tilemap tilemap { get; private set; }

    [SerializeField]
    public Tile tileUnknow;
    public Tile tileEmpty;
    public Tile tileMine;
    public Tile tileExploded;
    public Tile tileFlag;
    public Tile tileNumber1;
    public Tile tileNumber2;
    public Tile tileNumber3;
    public Tile tileNumber4;
    public Tile tileNumber5;
    public Tile tileNumber6;
    public Tile tileNumber7;
    public Tile tileNumber8;


    void Awake()
    {
        //初始化获取
        tilemap = this.GetComponent<Tilemap>();
    }

    //绘制地图的方法
    public void Draw(Cell[,] state)
    {
        //用来获取行列数
        int width = state.GetLength(0);
        int height = state.GetLength(1);

        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                Cell cell = new Cell();
                cell.revealed = true;
                cell = state[x, y];
                tilemap.SetTile(cell.position, GetTile(cell));
            }
        }
    }

    private Tile GetTile(Cell cell)
    {
        //返回显示的瓦片
        if (cell.revealed)
        {
            return GetRvealedTile(cell);
        }
        //返回被标记的瓦片
        else if (cell.flagged)
        {
            return tileFlag;
        }
        //返回未知的瓦片
        else
        {
            return tileUnknow;
        }
    }

    //返回显示瓦片
    private Tile GetRvealedTile(Cell cell)
    {
        switch (cell.type)
        {
            case Cell.Type.Empty:
                return tileEmpty;
            case Cell.Type.Mine:
                return cell.exploded ? tileExploded : tileMine;
            case Cell.Type.Number:
                return GetNumberTile(cell.number);
            default:return null;
        }

    }

    //返回数字瓦片
    private Tile GetNumberTile(int number)
    {
        switch (number)
        {
            case 1:
                return tileNumber1;
            case 2:
                return tileNumber2;
            case 3:
                return tileNumber3;
            case 4:
                return tileNumber4;
            case 5:
                return tileNumber5;
            case 6:
                return tileNumber6;
            case 7:
                return tileNumber7;
            case 8:
                return tileNumber8;
            default:return null;
        }
    }
}
