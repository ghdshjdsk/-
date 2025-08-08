using System.Collections;
using System.Collections.Generic;
using Unity.Collections;
using UnityEngine;

public class Game : MonoBehaviour
{
    public int width = 16;
    public int height = 16;
    public int mineCount = 32;

    //private List<int[,]> mineList = new List<int[,]>();

    private bool isGameOver = false;
    private Borad borad;
    private Cell[,] state;

    private void Awake()
    {
        borad = this.GetComponentInChildren<Borad>();
    }

    void Start()
    {
        NewGame();
    }

    //创建游戏面板
    private void NewGame()
    {
        state = new Cell[width, height];

        GenerateCells();
        GenerateMine();
        GenerateNumber();

        Camera.main.transform.position = new Vector3(width / 2f, height / 2f, -10f);
        borad.Draw(state);
    }

    //用于将state初始化
    private void GenerateCells()
    {
        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                Cell cell = new Cell();
                cell.position = new Vector3Int(x, y, 0);
                cell.type = Cell.Type.Empty;
                state[x, y] = cell;
            }
        }
    }

    //创造地雷
    private void GenerateMine()
    {
        for (int i = 0; i < mineCount; i++)
        {
            int x = Random.Range(0, width);
            int y = Random.Range(0, height);

            IsMine(x, y);
        }
    }

    private void GenerateNumber()
    {
        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                Cell cell = state[x, y];
                if (cell.type == Cell.Type.Mine)
                {
                    continue;
                }
                cell.number = CountMines(x, y);
                if (cell.number > 0)
                {
                    cell.type = Cell.Type.Number;
                }

                state[x, y] = cell;
                //state[x, y].revealed = true;
            }
        }
    }

    //返回数字
    private int CountMines(int cellX, int cellY)
    {
        int count = 0;
        for (int adjacentX = -1; adjacentX <= 1; adjacentX++)
        {
            for (int adjacentY = -1; adjacentY <= 1; adjacentY++)
            {
                if (adjacentX == 0 && adjacentY == 0)
                {
                    continue;
                }
                int x = cellX + adjacentX;
                int y = cellY + adjacentY;

                if (GetCell(x, y).type == Cell.Type.Mine)
                {
                    count++;
                }
            }
        }
        return count;
    }

    private void IsMine(int x, int y)
    {
        if (state[x, y].type == Cell.Type.Mine)
        {
            x = Random.Range(0, width);
            y = Random.Range(0, height);
            IsMine(x, y);
        }
        else
        {
            state[x, y].type = Cell.Type.Mine;
            //state[x, y].revealed = true;
        }
    }

    void Update()
    {
        if (!isGameOver)
        {
            if (Input.GetMouseButtonDown(1))
            {
                Flag();
                checkedWinCondition();
            }
            else if (Input.GetMouseButtonDown(0))
            {
                Reveal();
            }
        }
    }

    private void Flag()
    {
        Vector3 mousePosition = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        Vector3Int cellPosition = borad.tilemap.WorldToCell(mousePosition);
        Cell cell = GetCell(cellPosition.x, cellPosition.y);
        if (cell.revealed || cell.type == Cell.Type.Invalid)
        {
            return;
        }

        cell.flagged = !cell.flagged;
        state[cellPosition.x, cellPosition.y] = cell;
        borad.Draw(state);
    }

    private Cell GetCell(int x, int y)
    {
        if (isVaild(x, y))
        {
            return state[x, y];
        }
        else
        {
            return new Cell();
        }
    }
    private bool isVaild(int x, int y)
    {
        return x >= 0 && x < width && y >= 0 && y < height;
    }

    private void Reveal()
    {
        Vector3 mousePosition = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        Vector3Int cellPosition = borad.tilemap.WorldToCell(mousePosition);
        Cell cell = GetCell(cellPosition.x, cellPosition.y);
        if (cell.revealed || cell.type == Cell.Type.Invalid || cell.flagged)
        {
            return;
        }

        switch (cell.type)
        {
            case Cell.Type.Empty:
                Flood(cell);
                checkedWinCondition();
                break;
            case Cell.Type.Mine:
                Explode(cell);
                borad.Draw(state);
                checkedWinCondition();
                break;
            default:
                cell.revealed = true;
                state[cellPosition.x, cellPosition.y] = cell;

                borad.Draw(state);
                checkedWinCondition();
                break;
        }
    }

    private void Explode(Cell cell)
    {
        Debug.Log("Game Over!");
        isGameOver = true;

        cell.revealed = true;
        cell.exploded = true;
        state[cell.position.x, cell.position.y] = cell;

        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                cell = state[x, y];
                if (state[x, y].type == Cell.Type.Mine)
                    state[x, y].revealed = true;
                state[x, y] = cell;
            }
        }
    }
    private void Flood(Cell cell)
    {
        if (cell.revealed) return;
        if (cell.type == Cell.Type.Mine || cell.type == Cell.Type.Invalid) return;

        cell.revealed = true;
        state[cell.position.x, cell.position.y] = cell;

        if (cell.type == Cell.Type.Empty)
        {
            Flood(GetCell(cell.position.x - 1, cell.position.y));
            Flood(GetCell(cell.position.x + 1, cell.position.y));
            Flood(GetCell(cell.position.x, cell.position.y - 1));
            Flood(GetCell(cell.position.x, cell.position.y + 1));
        }
        borad.Draw(state);
    }

    private void checkedWinCondition()
    {
        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                Cell cell = state[x, y];
                if (cell.type != Cell.Type.Mine && !cell.revealed)
                {
                    return;
                }
            }
            Debug.Log("You Win!");
            isGameOver = true;
        }
    }
}
