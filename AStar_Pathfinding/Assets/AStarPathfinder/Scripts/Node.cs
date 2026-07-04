namespace AStar
{
    public class Node
    {
        public Point point;

        // Cost from the start node.
        public int gCost;

        // Estimated cost to the goal.
        public int hCost;

        public bool isObstacle;
        public bool isOccupied;

        // Parent node used to rebuild the path.
        public Node previousNode;

        // Total estimated cost.
        public int FCost => gCost + hCost;
    }
}