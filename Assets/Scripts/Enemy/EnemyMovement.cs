
using UnityEngine;
using System.Collections.Generic;

public class EnemyMovement : MonoBehaviour
{
    [Header("Detection")]
    public float detectionRange = 15f;

    [Header("Movement")]
    public float moveSpeed = 9f;
    public float rotationSpeed = 10f;
    public float stoppingDistance = 2f;

    [Header("Line of Sight")]
    public LayerMask obstacleLayers;

    [Header("Pathfinding")]
    public AStarPathfinding pathfinding;
    public float pathUpdateInterval = 0.5f;
    public float waypointDistance = 0.5f;

    private Rigidbody rb;
    private Transform player;

    private bool playerDetected;

    private List<Vector3> currentPath;
    private int targetWaypoint;
    private float pathUpdateTimer;

    void Start()
    {
        rb = GetComponent<Rigidbody>();

        GameObject playerObject =
            GameObject.FindGameObjectWithTag("Player");

        if (playerObject != null)
        {
            player = playerObject.transform;
        }

        if (pathfinding == null)
        {
            pathfinding = FindAnyObjectByType<AStarPathfinding>();;
        }
    }

    void FixedUpdate()
    {
        if (player == null || pathfinding == null)
        {
            StopMovement();
            return;
        }

        Vector3 direction = player.position - transform.position;
        direction.y = 0;

        float distance = direction.magnitude;

        playerDetected = distance <= detectionRange;

        if (!playerDetected || distance <= stoppingDistance)
        {
            currentPath = null;
            StopMovement();
            return;
        }

        direction.Normalize();

        if (HasLineOfSight())
        {
            currentPath = null;
            MoveTowardsPlayer(direction);
        }
        else
        {
            FollowPath();
        }
    }

    bool HasLineOfSight()
    {
        Vector3 rayOrigin =
            transform.position + Vector3.up * 0.5f;

        Vector3 targetPosition =
            player.position + Vector3.up * 1f;

        Vector3 direction =
            targetPosition - rayOrigin;

        return !Physics.Raycast(
            rayOrigin,
            direction.normalized,
            direction.magnitude,
            obstacleLayers
        );
    }

    void FollowPath()
    {
        pathUpdateTimer -= Time.fixedDeltaTime;

        if (currentPath == null || pathUpdateTimer <= 0)
        {
            currentPath = pathfinding.FindPath(
                transform.position,
                player.position
            );

            targetWaypoint = 0;
            pathUpdateTimer = pathUpdateInterval;
        }

        if (currentPath == null || currentPath.Count == 0)
        {
            StopMovement();
            return;
        }

        Vector3 waypoint = currentPath[targetWaypoint];

        Vector3 direction = waypoint - transform.position;
        direction.y = 0;

        if (direction.magnitude <= waypointDistance)
        {
            targetWaypoint++;

            if (targetWaypoint >= currentPath.Count)
            {
                currentPath = null;
                StopMovement();
                return;
            }

            waypoint = currentPath[targetWaypoint];

            direction = waypoint - transform.position;
            direction.y = 0;
        }

        MoveTowardsPlayer(direction.normalized);
    }

    void MoveTowardsPlayer(Vector3 direction)
    {
        Vector3 movement = direction * moveSpeed;

        rb.linearVelocity = new Vector3(
            movement.x,
            rb.linearVelocity.y,
            movement.z
        );

        Quaternion targetRotation =
            Quaternion.LookRotation(direction);

        Quaternion newRotation = Quaternion.Slerp(
            rb.rotation,
            targetRotation,
            rotationSpeed * Time.fixedDeltaTime
        );

        rb.MoveRotation(newRotation);
    }

    void StopMovement()
    {
        rb.linearVelocity = new Vector3(
            0,
            rb.linearVelocity.y,
            0
        );
    }
}
