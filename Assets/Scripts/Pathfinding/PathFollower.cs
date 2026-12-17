using System.Collections.Generic;
using UnityEngine;

public class PathFollower : MonoBehaviour
{
    [SerializeField] private AStar pathfinder;
    [SerializeField] private NavigationGrid grid;
    [SerializeField] private Transform destination;

    [SerializeField] private float moveSpeed = 4f;
    [SerializeField] private float heightOffset = 1f;
    [SerializeField] private float retryInterval = 0.5f;

    [SerializeField] private int pathCalculations;

    public bool HasArrived { get; private set; }

    private List<Vector3> path;
    private int waypointIndex;
    private Vector2Int previousTargetCell;
    private float nextRetryTime;

    private void Update()
    {
        if (destination == null)
            return;

        Vector2Int targetCell =
            grid.WorldToCell(destination.position);

        if (targetCell != previousTargetCell ||
            (path == null && Time.time >= nextRetryTime))
        {
            RecalculatePath();
        }

        if (path == null)
            return;

        if (waypointIndex >= path.Count)
        {
            HasArrived = true;
            return;
        }

        Vector2Int nextCell =
            grid.WorldToCell(path[waypointIndex]);

        if (!grid.TryGetWalkablePosition(nextCell, out _))
        {
            RecalculatePath();
            return;
        }

        Vector3 waypoint = path[waypointIndex] +
                           Vector3.up * heightOffset;

        transform.position = Vector3.MoveTowards(
            transform.position,
            waypoint,
            moveSpeed * Time.deltaTime
        );

        if (Vector3.Distance(transform.position, waypoint) < 0.05f)
        {
            waypointIndex++;
        }
    }

    public void SetDestination(Transform newDestination)
    {
        if (destination == newDestination)
            return;

        destination = newDestination;
        path = null;
        waypointIndex = 0;
        HasArrived = false;
        nextRetryTime = 0f;
    }

    public void Stop()
    {
        SetDestination(null);
    }

    private void RecalculatePath()
    {
        previousTargetCell =
            grid.WorldToCell(destination.position);

        path = pathfinder.FindPath(
            transform.position,
            destination.position
        );

        waypointIndex = 0;
        HasArrived = false;
        nextRetryTime = Time.time + retryInterval;

        pathCalculations++;
    }

    private void OnDrawGizmosSelected()
    {
        if (path == null)
            return;

        Gizmos.color = Color.yellow;

        Vector3 previous = transform.position;

        for (int i = waypointIndex; i < path.Count; i++)
        {
            Vector3 point = path[i] + Vector3.up * heightOffset;

            Gizmos.DrawLine(previous, point);

            previous = point;
        }
    }
}