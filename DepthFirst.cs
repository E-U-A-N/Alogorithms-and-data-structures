using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace pathFinderAssesment
{
    internal class DepthFirst: IPathFinder
    {
        public bool FindPath(int[,]map,Coord start,Coord goal,ref LinkedList<Coord> path)
        {
            //create open and closed stacks
            Stack<SearchNode> open = new Stack<SearchNode>();
            Stack<SearchNode> closed = new Stack<SearchNode>();
            open.Push(new SearchNode(start));

            //keep runnig as there are nodes left to explore
            while (!open.IsEmpty())
            {
                SearchNode current = open.Pop();
                if (current.Position.Row == goal.Row && current.Position.Col == goal.Col)
                {
                    path = PathHelper.BuildPathList(current);
                    return true;
                }
                //if goal is reached build path
                closed.Push(current);
                int[] dRow = { 0, 1, 0, -1 };
                int[] dCol = { -1, 0, 1, 0 };

                for(int i = 0; i < 4; i++)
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
                    open.Push(nextNode);
                }
            }
            return false;
        }

    }
}
