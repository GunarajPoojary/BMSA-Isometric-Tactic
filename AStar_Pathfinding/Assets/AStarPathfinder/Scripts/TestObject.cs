using UnityEngine;
using AStar;
using System;
using System.Collections.Generic;

public class TestObject : MonoBehaviour
{
    public Vector2Int mapSize;
    public Vector2Int startNode;
    public Vector2Int endNode;
    public Vector2Int[] obstacles;
    private Action createPath;
    private AStarPathfinder _pathfinder = new AStarPathfinder();
    private Node[,] _nodes;
    private List<Point> _points= new List<Point>();

    private void Awake()
    {
        _nodes = new Node[mapSize.x, mapSize.y];

        for (int x = 0; x < mapSize.x; x++)
        {
            for (int y = 0; y < mapSize.y; y++)
            {
                Node node = new Node
                {
                    point = new Point() { x = x, y = y }
                };

                _nodes[x, y] = node;

            }
        }

        foreach (Vector2Int obstacle in obstacles)
        {
            _nodes[obstacle.x, obstacle.y].isObstacle = true;
        }
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            _points = _points == null ? _pathfinder.GetPath(_nodes, _nodes[startNode.x, startNode.y], _nodes[endNode.x, endNode.y]) : null;

            createPath = _points != null ? CreatePath : null;
        }
    }

    private void CreatePath()
    {
        Gizmos.color = Color.blue;

        for (int i = 0; i < _points.Count; i++)
        {
            Gizmos.DrawCube(new Vector3(_points[i].x, 0, _points[i].y), Vector3.one * 0.6f);
        }
    }

    private void OnDrawGizmos()
    {
        if (_nodes == null || _nodes.Length <= 0) return;

        for (int x = 0; x < _nodes.GetLength(0); x++)
        {
            for (int y = 0; y < _nodes.GetLength(1); y++)
            {
                if (x == startNode.x && y == startNode.y)
                {
                    Gizmos.color = Color.green;
                }
                else if (x == endNode.x && y == endNode.y)
                {
                    Gizmos.color = Color.red;
                }
                else if (_nodes[x, y].isObstacle)
                {
                    Gizmos.color = Color.black;
                }
                else
                {
                    Gizmos.color = Color.grey;
                }

                Gizmos.DrawCube(new Vector3(x, 0, y), Vector3.one * 0.9f);
            }
        }

        createPath?.Invoke();
    }
}