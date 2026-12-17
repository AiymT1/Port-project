using UnityEngine;

public class NavigationGrid : MonoBehaviour
{
    [SerializeField] private Collider ground;
    [SerializeField] private Collider dock;

    [SerializeField] private LayerMask walkableMask;
    [SerializeField] private LayerMask obstacleMask;

    [SerializeField] private float cellSize = 1f;
    [SerializeField] private float agentRadius = 0.5f;

    private Bounds bounds;

    public int Width { get; private set; }
    public int Height { get; private set; }

    private void Awake()
    {
        bounds = ground.bounds;
        bounds.Encapsulate(dock.bounds);

        Width = Mathf.CeilToInt(bounds.size.x / cellSize);
        Height = Mathf.CeilToInt(bounds.size.z / cellSize);
    }

    public Vector2Int WorldToCell(Vector3 position)
    {
        int x = Mathf.FloorToInt(
            (position.x - bounds.min.x) / cellSize
        );

        int z = Mathf.FloorToInt(
            (position.z - bounds.min.z) / cellSize
        );

        return new Vector2Int(x, z);
    }

    public bool TryGetWalkablePosition(
        Vector2Int cell, out Vector3 position)
    {
        position = Vector3.zero;

        if (cell.x < 0 || cell.x >= Width ||
            cell.y < 0 || cell.y >= Height)
            return false;

        float x = bounds.min.x + (cell.x + 0.5f) * cellSize;
        float z = bounds.min.z + (cell.y + 0.5f) * cellSize;

        Vector3 origin = new Vector3(
            x, bounds.max.y + 10f, z
        );

        if (!Physics.Raycast(
            origin, Vector3.down, out RaycastHit hit,
            bounds.size.y + 20f, walkableMask))
            return false;

        position = hit.point;

        Vector3 checkPosition = position + Vector3.up;

        return !Physics.CheckBox(
            checkPosition,
            new Vector3(agentRadius, 0.9f, agentRadius),
            Quaternion.identity,
            obstacleMask,
            QueryTriggerInteraction.Ignore
        );
    }

    private void OnDrawGizmosSelected()
    {
        if (!Application.isPlaying)
            return;

        for (int x = 0; x < Width; x++)
        {
            for (int z = 0; z < Height; z++)
            {
                Vector2Int cell = new Vector2Int(x, z);

                bool walkable = TryGetWalkablePosition(
                    cell, out Vector3 position
                );

                if (walkable)
                {
                    Gizmos.color = Color.green;

                    Gizmos.DrawWireCube(
                        position + Vector3.up * 0.1f,
                        new Vector3(cellSize, 0.1f, cellSize)
                    );
                }
            }
        }
    }
}