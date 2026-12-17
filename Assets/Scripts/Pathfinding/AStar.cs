using System.Collections.Generic;
using UnityEngine;

public class AStar : MonoBehaviour
{
    [SerializeField] private NavigationGrid grid;

    private readonly Vector2Int[] directions =
    {
        Vector2Int.up,
        Vector2Int.down,
        Vector2Int.left,
        Vector2Int.right
    };

    public List<Vector3> FindPath(Vector3 start, Vector3 target)
    {
        Vector2Int startCell = grid.WorldToCell(start);
        Vector2Int targetCell = grid.WorldToCell(target);

        if (!grid.TryGetWalkablePosition(startCell, out _) ||
            !grid.TryGetWalkablePosition(targetCell, out _))
            return null;

        List<Vector2Int> open = new List<Vector2Int>();
        HashSet<Vector2Int> closed = new HashSet<Vector2Int>();

        Dictionary<Vector2Int, int> gCost =
            new Dictionary<Vector2Int, int>();

        Dictionary<Vector2Int, Vector2Int> parents =
            new Dictionary<Vector2Int, Vector2Int>();

        open.Add(startCell);
        gCost[startCell] = 0;

        while (open.Count > 0)
        {
            Vector2Int current = open[0];

            foreach (Vector2Int cell in open)
            {
                if (gCost[cell] + Heuristic(cell, targetCell) <
                    gCost[current] + Heuristic(current, targetCell))
                {
                    current = cell;
                }
            }

            if (current == targetCell)
                return BuildPath(parents, startCell, targetCell);

            open.Remove(current);
            closed.Add(current);

            foreach (Vector2Int direction in directions)
            {
                Vector2Int neighbor = current + direction;

                if (closed.Contains(neighbor) ||
                    !grid.TryGetWalkablePosition(neighbor, out _))
                    continue;

                int newCost = gCost[current] + 1;

                if (!gCost.ContainsKey(neighbor) ||
                    newCost < gCost[neighbor])
                {
                    gCost[neighbor] = newCost;
                    parents[neighbor] = current;

                    if (!open.Contains(neighbor))
                        open.Add(neighbor);
                }
            }
        }

        return null;
    }

    private int Heuristic(Vector2Int a, Vector2Int b)
    {
        return Mathf.Abs(a.x - b.x) + Mathf.Abs(a.y - b.y);
    }

    private List<Vector3> BuildPath(
        Dictionary<Vector2Int, Vector2Int> parents,
        Vector2Int start,
        Vector2Int target)
    {
        List<Vector3> path = new List<Vector3>();

        Vector2Int current = target;

        while (current != start)
        {
            if (!grid.TryGetWalkablePosition(current, out Vector3 position))
                return null;

            path.Add(position);
            current = parents[current];
        }

        path.Reverse();

        return path;
    }
}