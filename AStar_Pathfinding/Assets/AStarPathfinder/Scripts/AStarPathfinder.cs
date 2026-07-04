using System;
using System.Collections.Generic;

namespace AStar
{
    public class AStarPathfinder
    {
        private Node[,] _nodes;

        private readonly List<Node> _openList = new();
        private readonly HashSet<Node> _closedList = new();

        /// <summary>
        /// Finds the shortest path between two nodes.
        /// Returns null if no path exists.
        /// </summary>
        public List<Point> GetPath(Node[,] nodes, Node startNode, Node endNode)
        {
            _nodes = nodes;

            _openList.Clear();
            _closedList.Clear();

            // Reset every node before running A*
            foreach (Node node in nodes)
            {
                node.gCost = int.MaxValue;
                node.hCost = 0;
                node.previousNode = null;
            }

            startNode.gCost = 0;
            startNode.hCost = CalculateHeuristic(startNode.point, endNode.point);

            _openList.Add(startNode);

            while (_openList.Count > 0)
            {
                // Choose the node with the smallest F cost.
                Node currentNode = GetLowestFCostNode();

                // Goal reached.
                if (currentNode == endNode)
                {
                    return BuildPath(endNode);
                }

                _openList.Remove(currentNode);
                _closedList.Add(currentNode);

                foreach (Node neighbour in GetNeighbours(currentNode))
                {
                    // Ignore nodes that were already processed.
                    if (_closedList.Contains(neighbour))
                        continue;

                    // Cost to move from current node to neighbour.
                    // Horizontal/Vertical movement costs 1.
                    int tentativeGCost = currentNode.gCost + 1;

                    // If this route isn't better, ignore it.
                    if (tentativeGCost >= neighbour.gCost)
                        continue;

                    // We found a better route.
                    neighbour.previousNode = currentNode;
                    neighbour.gCost = tentativeGCost;
                    neighbour.hCost = CalculateHeuristic(neighbour.point, endNode.point);

                    if (!_openList.Contains(neighbour))
                    {
                        _openList.Add(neighbour);
                    }
                }
            }

            // No path found.
            return null;
        }

        /// <summary>
        /// Returns the node with the smallest F cost.
        /// If two nodes have the same F cost,
        /// prefer the one closer to the goal.
        /// </summary>
        private Node GetLowestFCostNode()
        {
            Node lowest = _openList[0];

            for (int i = 1; i < _openList.Count; i++)
            {
                Node current = _openList[i];

                if (current.FCost < lowest.FCost ||
                    (current.FCost == lowest.FCost &&
                     current.hCost < lowest.hCost))
                {
                    lowest = current;
                }
            }

            return lowest;
        }

        /// <summary>
        /// Returns all valid walkable neighbours.
        /// (4-direction movement)
        /// </summary>
        private IEnumerable<Node> GetNeighbours(Node node)
        {
            int width = _nodes.GetLength(0);
            int height = _nodes.GetLength(1);

            int x = node.point.x;
            int y = node.point.y;

            // Right
            if (x + 1 < width)
            {
                Node neighbour = _nodes[x + 1, y];
                if (IsWalkable(neighbour))
                    yield return neighbour;
            }

            // Left
            if (x - 1 >= 0)
            {
                Node neighbour = _nodes[x - 1, y];
                if (IsWalkable(neighbour))
                    yield return neighbour;
            }

            // Up
            if (y + 1 < height)
            {
                Node neighbour = _nodes[x, y + 1];
                if (IsWalkable(neighbour))
                    yield return neighbour;
            }

            // Down
            if (y - 1 >= 0)
            {
                Node neighbour = _nodes[x, y - 1];
                if (IsWalkable(neighbour))
                    yield return neighbour;
            }
        }

        /// <summary>
        /// Walkable means the node isn't blocked.
        /// </summary>
        private bool IsWalkable(Node node)
        {
            return !node.isObstacle && !node.isOccupied;
        }

        /// <summary>
        /// Manhattan distance heuristic.
        /// Best for 4-direction movement.
        /// </summary>
        private int CalculateHeuristic(Point start, Point end)
        {
            return Math.Abs(start.x - end.x) +
                   Math.Abs(start.y - end.y);
        }

        /// <summary>
        /// Builds the final path by following parent nodes.
        /// </summary>
        private List<Point> BuildPath(Node endNode)
        {
            List<Point> path = new();

            Node current = endNode;

            while (current != null)
            {
                path.Add(current.point);
                current = current.previousNode;
            }

            path.Reverse();
            return path;
        }
    }
}