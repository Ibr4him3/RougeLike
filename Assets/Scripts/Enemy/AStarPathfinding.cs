
using System.Collections.Generic;
using UnityEngine;

public class AStarPathfinding : MonoBehaviour
{
    [Header("Grid Settings")]
    public Vector2 gridWorldSize = new Vector2(30, 30);
    public float nodeRadius = 0.5f;

    [Header("Collision Settings")]
    public LayerMask obstacleMask;
    public LayerMask groundMask;
    public float groundCheckHeight = 10f;
    public float enemyHeight = 2f;

    private Node[,] grid;
    private float nodeDiameter;
    private int gridSizeX;
    private int gridSizeY;

    // Stores the information for each position on the grid.
    private class Node
    {
        public bool walkable;
        public Vector3 worldPosition;

        public int gridX;
        public int gridY;

        public int gCost;
        public int hCost;

        public Node parent;

        // The total cost of reaching this node.
        public int fCost
        {
            get { return gCost + hCost; }
        }

        public Node(bool walkable, Vector3 worldPosition, int gridX, int gridY)
        {
            this.walkable = walkable;
            this.worldPosition = worldPosition;
            this.gridX = gridX;
            this.gridY = gridY;
        }
    }

    void Awake()
    {
        CreateGrid();
    }

    void CreateGrid()
    {
        nodeDiameter = nodeRadius * 2;

        gridSizeX = Mathf.RoundToInt(gridWorldSize.x / nodeDiameter);
        gridSizeY = Mathf.RoundToInt(gridWorldSize.y / nodeDiameter);

        grid = new Node[gridSizeX, gridSizeY];

        Vector3 bottomLeft = transform.position
            - Vector3.right * gridWorldSize.x / 2
            - Vector3.forward * gridWorldSize.y / 2;

        for (int x = 0; x < gridSizeX; x++)
        {
            for (int y = 0; y < gridSizeY; y++)
            {
                // Finds the world position of the current grid node.
                Vector3 worldPoint = bottomLeft
                    + Vector3.right * (x * nodeDiameter + nodeRadius)
                    + Vector3.forward * (y * nodeDiameter + nodeRadius);

                RaycastHit hit;

                // Checks if there is ground underneath this position.
                bool hasGround = Physics.Raycast(
                    worldPoint + Vector3.up * groundCheckHeight,
                    Vector3.down,
                    out hit,
                    groundCheckHeight * 2,
                    groundMask
                );

                if (!hasGround)
                {
                    grid[x, y] = new Node(false, worldPoint, x, y);
                    continue;
                }

                Vector3 groundPosition = hit.point;

                // Checks if an enemy can fit at this position.
                Vector3 bottom = groundPosition + Vector3.up * nodeRadius;
                Vector3 top = groundPosition + Vector3.up * (enemyHeight - nodeRadius);

                bool blocked = Physics.CheckCapsule(
                    bottom,
                    top,
                    nodeRadius,
                    obstacleMask
                );

                grid[x, y] = new Node(!blocked, groundPosition, x, y);
            }
        }
    }

    public List<Vector3> FindPath(Vector3 startPosition, Vector3 targetPosition)
    {
        Node startNode = NodeFromWorldPoint(startPosition);
        Node targetNode = NodeFromWorldPoint(targetPosition);

        // A path cannot be created if either position is blocked.
        if (!startNode.walkable || !targetNode.walkable)
        {
            return null;
        }

        List<Node> openSet = new List<Node>();
        HashSet<Node> closedSet = new HashSet<Node>();

        openSet.Add(startNode);

        while (openSet.Count > 0)
        {
            Node currentNode = openSet[0];

            // Finds the node with the lowest total movement cost.
            foreach (Node node in openSet)
            {
                if (node.fCost < currentNode.fCost ||
                    (node.fCost == currentNode.fCost &&
                     node.hCost < currentNode.hCost))
                {
                    currentNode = node;
                }
            }

            openSet.Remove(currentNode);
            closedSet.Add(currentNode);

            // The target has been reached, so the path can be returned.
            if (currentNode == targetNode)
            {
                return RetracePath(startNode, targetNode);
            }

            foreach (Node neighbour in GetNeighbours(currentNode))
            {
                if (!neighbour.walkable || closedSet.Contains(neighbour))
                {
                    continue;
                }

                int newMovementCost = currentNode.gCost
                    + GetDistance(currentNode, neighbour);

                bool isBetterPath = newMovementCost < neighbour.gCost;

                if (isBetterPath || !openSet.Contains(neighbour))
                {
                    neighbour.gCost = newMovementCost;
                    neighbour.hCost = GetDistance(neighbour, targetNode);

                    neighbour.parent = currentNode;

                    if (!openSet.Contains(neighbour))
                    {
                        openSet.Add(neighbour);
                    }
                }
            }
        }

        // No suitable path was found.
        return null;
    }

    List<Node> GetNeighbours(Node node)
    {
        List<Node> neighbours = new List<Node>();

        // Checks the surrounding nodes, including diagonal positions.
        for (int x = -1; x <= 1; x++)
        {
            for (int y = -1; y <= 1; y++)
            {
                if (x == 0 && y == 0)
                {
                    continue;
                }

                int checkX = node.gridX + x;
                int checkY = node.gridY + y;

                // Makes sure the position is inside the grid.
                if (checkX < 0 || checkX >= gridSizeX ||
                    checkY < 0 || checkY >= gridSizeY)
                {
                    continue;
                }

                // Stops enemies moving diagonally through wall corners.
                if (x != 0 && y != 0)
                {
                    if (!grid[node.gridX + x, node.gridY].walkable ||
                        !grid[node.gridX, node.gridY + y].walkable)
                    {
                        continue;
                    }
                }

                neighbours.Add(grid[checkX, checkY]);
            }
        }

        return neighbours;
    }

    List<Vector3> RetracePath(Node startNode, Node endNode)
    {
        List<Vector3> path = new List<Vector3>();

        Node currentNode = endNode;

        // Follows the parent nodes backwards to rebuild the path.
        while (currentNode != startNode)
        {
            path.Add(currentNode.worldPosition);
            currentNode = currentNode.parent;
        }

        path.Reverse();

        return path;
    }

    Node NodeFromWorldPoint(Vector3 worldPosition)
    {
        Vector3 bottomLeft = transform.position
            - Vector3.right * gridWorldSize.x / 2
            - Vector3.forward * gridWorldSize.y / 2;

        // Converts the world position into grid coordinates.
        int x = Mathf.RoundToInt(
            (worldPosition.x - bottomLeft.x - nodeRadius) / nodeDiameter
        );

        int y = Mathf.RoundToInt(
            (worldPosition.z - bottomLeft.z - nodeRadius) / nodeDiameter
        );

        // Keeps the coordinates inside the grid boundaries.
        x = Mathf.Clamp(x, 0, gridSizeX - 1);
        y = Mathf.Clamp(y, 0, gridSizeY - 1);

        return grid[x, y];
    }

    int GetDistance(Node nodeA, Node nodeB)
    {
        int distanceX = Mathf.Abs(nodeA.gridX - nodeB.gridX);
        int distanceY = Mathf.Abs(nodeA.gridY - nodeB.gridY);

        // Diagonal movement costs 14, while straight movement costs 10.
        if (distanceX > distanceY)
        {
            return 14 * distanceY + 10 * (distanceX - distanceY);
        }

        return 14 * distanceX + 10 * (distanceY - distanceX);
    }
}
