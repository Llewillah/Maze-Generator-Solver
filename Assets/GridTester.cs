using UnityEngine;

public class GridTester : MonoBehaviour
{
    public GameObject tile;
    Grid grid;
    public int x;
    public int y;
    public float cellSize;

    int startX;
    int startY;
    bool firstGen = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        grid = new Grid(x, y, cellSize, transform.position, this, 0.02f);
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public GameObject SpawnTile(Vector2 pos) 
    {
        return Instantiate(tile, pos, Quaternion.identity);
    }

    public void GenerateMaze() 
    {
        if (!grid.generating)
        {
            firstGen = true;
            grid.generating = true;

            startY = Random.Range(1, y);
            startX = Random.Range(1, x);

            if (startY % 2 == 0)
            {
                startY--;
            }

            StartCoroutine(grid.CreateMaze(1, startY));
        }
    }

    public void SolveMaze() 
    {
        if (!grid.generating && firstGen) 
        {
            grid.generating = true;
            firstGen = false;
            StartCoroutine(grid.SolveMaze(1, startY));
            
        }
    }
}
