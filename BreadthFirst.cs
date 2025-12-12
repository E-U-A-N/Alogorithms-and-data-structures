using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace pathFinderAssesment
{
    internal class BreadthFirst:IPathFinder
    {
        //tries to find the path from the start to the goal
        public bool FindPath(int[,]map,Coord start,Coord goal, ref LinkedList<Coord> path)
        {
            //create open and closed lists 
            Queue<SearchNode> open = new Queue<SearchNode>();
            Queue<SearchNode> closed = new Queue<SearchNode>();

            open.Enqueue(new SearchNode(start));

            //keep running while there are nodes to explore 
            while (!open.IsEmpty())
            {
                SearchNode current = open.Dequeue();

                if(current.Position.Row == goal.Row && current.Position.Col == goal.Col)
                {
                    path = PathHelper.BuildPathList(current);
                    return true;
                }
                closed.Enqueue(current);
                int[] dRow = { -1, 0, 1, 0 };
                int[] dCol = { 0, 1, 0, -1 };
                //up,right,down,left

                for (int i = 0; i < 4; i++)
                {
                    int newRow = current.Position.Row + dRow[i];
                    int newCol = current.Position.Col + dCol[i];
                    Coord nextPos = new Coord(newRow, newCol);

                    if (newRow < 0 || newRow >= map.GetLength(0) || newCol < 0 || newCol >= map.GetLength(1))
                        continue;

                    if (map[newRow, newCol] == 0)
                        continue;

                    SearchNode nextNode = new SearchNode(nextPos);

                    if (open.Contains(nextNode) || closed.Contains(nextNode))
                        continue;

                    nextNode.Predecessor = current;
                    open.Enqueue(nextNode);
                }
            }
            return false;
        }
    }
}
