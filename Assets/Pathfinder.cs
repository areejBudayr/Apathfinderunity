using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Pathfinder : MonoBehaviour
{
    public GridGenerator gridGenerator;
    public float stepDelay = 0.05f;

    private const int MOVE_STRAIGHT_COST = 10;

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            RunAStarFromButton();
        }
    }

    public void RunAStarFromButton()
    {
        StopAllCoroutines();
        StartCoroutine(RunAStarCoroutine());
    }

    public void ResetGrid()
    {
        if (gridGenerator == null || gridGenerator.grid == null) return;

        Cell[,] grid = gridGenerator.grid;

        foreach (Cell c in grid)
        {
            if (c == null) continue;

            if (c.isWall) c.SetWall();
            else c.SetBase();

            c.ClearCosts();
        }

        if (gridGenerator.startCell != null)
            gridGenerator.startCell.SetAsStart();

        if (gridGenerator.endCell != null)
            gridGenerator.endCell.SetAsEnd();
    }

    IEnumerator RunAStarCoroutine()
    {
        if (gridGenerator == null || gridGenerator.grid == null) yield break;

        Cell start = gridGenerator.startCell;
        Cell end = gridGenerator.endCell;
        Cell[,] grid = gridGenerator.grid;

        foreach (Cell c in grid)
        {
            if (c == null) continue;

            c.ClearCosts();

            if (c == start) c.SetAsStart();
            else if (c == end) c.SetAsEnd();
            else if (c.isWall) c.SetWall();
            else c.SetBase();
        }

        List<Cell> openSet = new List<Cell>();
        HashSet<Cell> closedSet = new HashSet<Cell>();
        Dictionary<Cell, Cell> cameFrom = new Dictionary<Cell, Cell>();

        foreach (Cell c in grid)
        {
            if (c == null) continue;

            c.gCost = int.MaxValue;
            c.hCost = 0;
            c.UpdateCostTexts();
        }

        start.gCost = 0;
        start.hCost = Heuristic(start, end);
        start.UpdateCostTexts();

        openSet.Add(start);

        while (openSet.Count > 0)
        {
            Cell current = openSet[0];

            foreach (Cell c in openSet)
            {
                if (c.fCost < current.fCost ||
                    (c.fCost == current.fCost && c.hCost < current.hCost))
                {
                    current = c;
                }
            }

            if (current == end)
            {
                yield return StartCoroutine(ReconstructPathCoroutine(cameFrom, current, start, end));
                yield break;
            }

            openSet.Remove(current);
            closedSet.Add(current);

            if (current != start && current != end && !current.isWall)
                current.SetAsClosed();

            foreach (Cell neighbor in GetNeighbors(current, grid))
            {
                if (neighbor == null) continue;
                if (neighbor.isWall || closedSet.Contains(neighbor)) continue;

                int moveCost = GetDistance(current, neighbor);
                int tentativeG = current.gCost + moveCost;

                if (tentativeG < neighbor.gCost)
                {
                    cameFrom[neighbor] = current;
                    neighbor.gCost = tentativeG;
                    neighbor.hCost = Heuristic(neighbor, end);
                    neighbor.UpdateCostTexts();

                    if (!openSet.Contains(neighbor))
                    {
                        openSet.Add(neighbor);
                        if (neighbor != start && neighbor != end)
                            neighbor.SetAsOpen();
                    }
                }
            }

            yield return new WaitForSeconds(stepDelay);
        }
    }

    int Heuristic(Cell a, Cell b)
    {
        return GetDistance(a, b);
    }

    int GetDistance(Cell a, Cell b)
    {
        int xDistance = Mathf.Abs(a.x - b.x);
        int yDistance = Mathf.Abs(a.y - b.y);
        return (xDistance + yDistance) * MOVE_STRAIGHT_COST;
    }

    IEnumerator ReconstructPathCoroutine(Dictionary<Cell, Cell> cameFrom, Cell current, Cell start, Cell end)
    {
        List<Cell> path = new List<Cell>();
        path.Add(current);

        while (cameFrom.ContainsKey(current))
        {
            current = cameFrom[current];
            path.Add(current);
        }

        path.Reverse();

        foreach (Cell c in path)
        {
            if (c != start && c != end)
                c.SetAsPath();

            yield return new WaitForSeconds(stepDelay);
        }
    }

    List<Cell> GetNeighbors(Cell c, Cell[,] grid)
    {
        List<Cell> list = new List<Cell>();
        int w = gridGenerator.width;
        int h = gridGenerator.height;

        TryAdd(list, c.x + 1, c.y, grid, w, h);
        TryAdd(list, c.x - 1, c.y, grid, w, h);
        TryAdd(list, c.x, c.y + 1, grid, w, h);
        TryAdd(list, c.x, c.y - 1, grid, w, h);

        return list;
    }

    void TryAdd(List<Cell> list, int x, int y, Cell[,] grid, int w, int h)
    {
        if (x >= 0 && y >= 0 && x < w && y < h)
            list.Add(grid[x, y]);
    }
}
