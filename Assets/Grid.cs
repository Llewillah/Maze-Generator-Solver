using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GridNode
{
    public GridNode prevNode = null;
    public int x, y, count = 0;
    public GameObject tile;
    public bool visited = false;
    public bool wall = true;
    public bool end = false;
    public GridNode(int x, int y)
    {
        this.x = x;
        this.y = y;
    }
}


public class Grid
{
    public bool generating = false;
    GridNode[,] grid;
    int width, height;
    float cellSize;

    float timer;
    

    public Grid(int width, int height, float cellSize, Vector2 startPos, GridTester parent, float timer)
    {
        this.width = width;
        this.height = height;
        this.cellSize = cellSize;
        this.timer = timer;

        grid = new GridNode[width, height];

        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                grid[x, y] = new GridNode(x, y);
                grid[x, y].tile = parent.SpawnTile(new Vector2(startPos.x + x * cellSize, startPos.y + y * cellSize));
            }
        }
    }

    void ResetGrid() 
    {
        foreach (GridNode n in grid) 
        { 
            n.tile.GetComponent<SpriteRenderer>().color = Color.black;
            n.visited = false;
            n.wall = true;
            n.prevNode = null;
            n.end = false;
            n.count = 0;
        }
    }

    void SetEnd()
    {
        GridNode curHighest = grid[0,0];

        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                if (grid[x, y].count > curHighest.count && (x == 1 || x == width - 2 || y == 1 || y == height - 2))  
                { 
                    curHighest = grid[x, y];
                }
            }
        }


        if (curHighest.x == 1)
        {
            grid[curHighest.x - 1, curHighest.y].tile.GetComponent<SpriteRenderer>().color = Color.red;
            grid[curHighest.x - 1, curHighest.y].wall = false;
            grid[curHighest.x - 1, curHighest.y].end = true;
        }
        else if (curHighest.x == width - 2)
        {
            grid[curHighest.x + 1, curHighest.y].tile.GetComponent<SpriteRenderer>().color = Color.red;
            grid[curHighest.x + 1, curHighest.y].wall = false;
            grid[curHighest.x + 1, curHighest.y].end = true;
        }
        else if (curHighest.y == 1) 
        {
            grid[curHighest.x, curHighest.y - 1].tile.GetComponent<SpriteRenderer>().color = Color.red;
            grid[curHighest.x, curHighest.y - 1].wall = false;
            grid[curHighest.x, curHighest.y - 1].end = true;
        }
        else
        {
            grid[curHighest.x, curHighest.y + 1].tile.GetComponent<SpriteRenderer>().color = Color.red;
            grid[curHighest.x, curHighest.y + 1].wall = false;
            grid[curHighest.x, curHighest.y + 1].end = true;
        }
    }


    public IEnumerator CreateMaze(int startX, int startY)
    {
        ResetGrid();
        Stack<GridNode> stack = new Stack<GridNode>();

        stack.Push(grid[startX, startY]);
        float count = 0;

        while (stack.Count > 0)
        {
            count += Time.deltaTime;
            if (count >= timer)
            {
                GridNode cur = stack.Pop();
                cur.visited = true;
                cur.tile.GetComponent<SpriteRenderer>().color = Color.white;
                cur.wall = false;
                count = 0;
                List<GridNode> unvisited = new List<GridNode>();

                if (cur.x + 2 < width - 1 && !grid[cur.x + 2, cur.y].visited)
                {
                    unvisited.Add(grid[cur.x + 2, cur.y]);
                }

                if (cur.x - 2 > 0 && !grid[cur.x - 2, cur.y].visited)
                {
                    unvisited.Add(grid[cur.x - 2, cur.y]);
                }

                if (cur.y + 2 < height - 1 && !grid[cur.x, cur.y + 2].visited)
                {
                    unvisited.Add(grid[cur.x, cur.y + 2]);
                }

                if (cur.y - 2 > 0 && !grid[cur.x, cur.y - 2].visited)
                {
                    unvisited.Add(grid[cur.x, cur.y - 2]);
                }

                if (unvisited.Count > 0)
                {
                    int rand = Random.Range(0, unvisited.Count);
                    int difx = (unvisited[rand].x - cur.x) / 2;
                    int dify = (unvisited[rand].y - cur.y) / 2;
                    grid[cur.x + difx, cur.y + dify].tile.GetComponent<SpriteRenderer>().color = Color.white;
                    grid[cur.x + difx, cur.y + dify].wall = false;
                  
                    stack.Push(cur);
                    stack.Push(unvisited[rand]);
                    unvisited[rand].tile.GetComponent<SpriteRenderer>().color = Color.blue;
                    unvisited[rand].count = cur.count + 1;
                }
                else 
                {
                    cur.tile.GetComponent<SpriteRenderer>().color = Color.blue;
                }
            }
            yield return 0;

        }

        for (int x = 0; x < width; x++) 
        {
            for (int y = 0; y < height; y++)
            {
                if (!grid[x, y].wall) 
                {
                    grid[x, y].tile.GetComponent<SpriteRenderer>().color = Color.white;
                }
            }
        }

        SetEnd();
        grid[startX, startY].tile.GetComponent<SpriteRenderer>().color = Color.green;
        generating = false;

        yield return null;
    }

    public IEnumerator SolveMaze(int startX, int startY) 
    {
        foreach (GridNode n in grid) 
        {
            n.visited = false;
        }

        Queue<GridNode> queue = new Queue<GridNode>();
        float count = 0;
        GridNode finalTile = null;
        queue.Enqueue(grid[startX, startY]);
        grid[startX, startY].visited = true;
        while (queue.Count > 0) 
        {
            count += Time.deltaTime;
            if (count >= timer)
            {
                count = 0;
                GridNode cur = queue.Dequeue();

                if (cur.end)
                {
                    queue.Clear();
                    finalTile = cur.prevNode;
                    cur.tile.GetComponent<SpriteRenderer>().color = Color.red;
                    
                    break;
                }

                cur.tile.GetComponent<SpriteRenderer>().color = Color.maroon;

                if (!grid[cur.x + 1, cur.y].wall && !grid[cur.x + 1, cur.y].visited)
                {
                    grid[cur.x + 1, cur.y].prevNode = cur;
                    grid[cur.x + 1, cur.y].visited = true;
                    queue.Enqueue(grid[cur.x + 1, cur.y]);
                }

                if (!grid[cur.x - 1, cur.y].wall && !grid[cur.x - 1, cur.y].visited)
                {
                    grid[cur.x - 1, cur.y].prevNode = cur;
                    grid[cur.x - 1, cur.y].visited = true;
                    queue.Enqueue(grid[cur.x - 1, cur.y]);
                }

                if (!grid[cur.x, cur.y + 1].wall && !grid[cur.x, cur.y + 1].visited)
                {
                    grid[cur.x, cur.y + 1].prevNode = cur;
                    grid[cur.x, cur.y + 1].visited = true;
                    queue.Enqueue(grid[cur.x, cur.y + 1]);
                }

                if (!grid[cur.x, cur.y - 1].wall && !grid[cur.x, cur.y - 1].visited)
                {
                    grid[cur.x, cur.y - 1].prevNode = cur;
                    grid[cur.x, cur.y - 1].visited = true;
                    queue.Enqueue(grid[cur.x, cur.y - 1]);
                }

                
            }
            yield return 0;
        }

        foreach (GridNode n in grid) 
        {
            if (!n.wall && !n.end)
            {
                n.tile.GetComponent<SpriteRenderer>().color = Color.white;
            }
        }

        grid[startX, startY].tile.GetComponent<SpriteRenderer>().color = Color.green;

        while (finalTile.prevNode != null)  
        {
            count += Time.deltaTime;
            if (count >= timer)
            {
                count = 0;
                finalTile.tile.GetComponent<SpriteRenderer>().color = Color.maroon;
                finalTile = finalTile.prevNode;
            }
            yield return 0;
        }

        
        generating = false;
        yield return null;
    }
}
