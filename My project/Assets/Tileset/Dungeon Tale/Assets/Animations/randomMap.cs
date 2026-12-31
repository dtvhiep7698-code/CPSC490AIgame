// randomMap.cs
using UnityEngine;
using UnityEngine.Tilemaps;

public class randomMap : MonoBehaviour
{
    [Header("Kích thước map")]
    public int width = 18;
    public int height = 11;

    [Header("Tiles")]
    public Tilemap tilemap;
    public Tilemap goalTilemap;
    public TileBase wallTile;
    public TileBase spikeTile;
    public TileBase goalTile;

    [Header("Player")]
    public PlayerMoving player;

    public void OnRedrawButtonClick()
    {
        RegenerateMap();
        player.Respawn();
    }

    [Header("Spawn")]
    public GameObject playerPrefab;
    public float spikeChance = 0.05f;

    public int[,] maze;

    public void Awake()
    {
        GenerateMap();
        DrawMap();
        SpawnPlayer();
        PlaceGoal();
    }

    void GenerateMap()
    {
        maze = new int[width, height];

        for (int x = 0; x < width; x++)
            for (int y = 0; y < height; y++)
                maze[x, y] = (x == 0 || x == width - 1 || y == 0 || y == height - 1) ? 1 : 0;
    }

    void DrawMap()
    {
        int attempts = 0;
        do {
            // toàn bộ code DrawMap cũ của bạn ở đây
            tilemap.ClearAllTiles();
            goalTilemap.ClearAllTiles();
            // reset spike trong maze trước
            for (int x = 0; x < width; x++)
                for (int y = 0; y < height; y++)
                    if (maze[x, y] == 2) maze[x, y] = 0;

            Vector3Int offset = new Vector3Int(-width / 2, -height / 2, 0);
            for (int x = 0; x < width; x++)
            {
                for (int y = 0; y < height; y++)
                {
                    Vector3Int pos = new Vector3Int(x, y, 0) + offset;
                    if (maze[x, y] == 1) { tilemap.SetTile(pos, wallTile); continue; }

                    bool isSpawn = (x == 1 && y == 1);
                    bool isGoal  = (x == width - 2 && y == height - 2);
                    bool isAdjacentToSameBorder =
                        (y == 1        && maze[x, height - 2] == 2) ||
                        (y == height-2 && maze[x, 1]          == 2) ||
                        (x == 1        && maze[width - 2, y]  == 2) ||
                        (x == width-2  && maze[1, y]          == 2);

                    if (!isGoal && !isSpawn && !isAdjacentToSameBorder
                        && Random.value < spikeChance && spikeTile != null)
                    {
                        tilemap.SetTile(pos, spikeTile);
                        maze[x, y] = 2;
                    }
                }
            }
            attempts++;
        } while (!IsMapSolvable() && attempts < 100);

        if (attempts >= 100) Debug.LogWarning("Could not generate solvable map after 100 attempts!");
    }

    void SpawnPlayer()
    {
        if (playerPrefab == null) return;
        Vector3Int offset = new Vector3Int(-width / 2, -height / 2, 0);
        Vector3Int spawnCell = new Vector3Int(1, 1, 0) + offset;
        Vector3 spawnPos = tilemap.CellToWorld(spawnCell) + new Vector3(0.5f, 0.5f, 0);
        Instantiate(playerPrefab, spawnPos, Quaternion.identity);
    }

    void PlaceGoal()
    {
        if (goalTile == null || goalTilemap == null) return;
        Vector3Int offset = new Vector3Int(-width / 2, -height / 2, 0);
        Vector3Int goalCell = new Vector3Int(width - 2, height - 2, 0) + offset;

        goalTilemap.SetTile(goalCell, goalTile);
        goalTilemap.GetComponent<TilemapRenderer>().sortingOrder = 5;
    }

    public bool IsWall(int x, int y)
    {
        if (x < 0 || x >= width || y < 0 || y >= height) return true;
        return maze[x, y] == 1 || maze[x, y] == 2; // 2 = spike
    }

    public Vector3Int GetOffset() => new Vector3Int(-width / 2, -height / 2, 0);
    public Vector2Int GetGoalCell() => new Vector2Int(width - 2, height - 2);
    // randomMap.cs - thêm method này vào trước dấu } cuối cùng
    public void RegenerateMap()
    {
        GenerateMap();
        DrawMap();
        PlaceGoal();
    }

    bool IsMapSolvable()
    {
        var visited = new bool[width, height];
        var queue = new System.Collections.Generic.Queue<Vector2Int>();
        var start = new Vector2Int(1, 1);
        var goal = new Vector2Int(width - 2, height - 2);

        queue.Enqueue(start);
        visited[start.x, start.y] = true;

        Vector2Int[] dirs = { Vector2Int.up, Vector2Int.down, Vector2Int.left, Vector2Int.right };

        while (queue.Count > 0)
        {
            var cur = queue.Dequeue();
            if (cur == goal) return true;

            foreach (var d in dirs)
            {
                // Slide cho đến khi gặp tường — giống logic player
                var next = cur;
                while (true)
                {
                    var check = next + d;
                    if (IsWall(check.x, check.y)) break;
                    next = check;
                }
                if (next != cur && !visited[next.x, next.y])
                {
                    visited[next.x, next.y] = true;
                    queue.Enqueue(next);
                }
            }
        }
        return false;
    }
}