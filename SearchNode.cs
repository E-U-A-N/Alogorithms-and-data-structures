using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace pathFinderAssesment
{
    //uses read only to make sure that coordiantes cannot be changed once created
    public readonly struct Coord
    {
        public int Row { get; }
        public int Col { get; }

        public Coord(int row, int col)
        {
            Row = row;
            Col = col;
        }
    }

    //stores the map position and information such as previos node and cost  values
    public class SearchNode
    {
        public Coord Position { get; }
        public int Cost { get; set; }
        public int Score { get; set; }
        public int Estimate => Cost + Score;
        public SearchNode? Predecessor { get; set; }

        //creates a new search node
        public SearchNode(Coord pos, int cost = 0, int score = 0, SearchNode? pred = null)
        {
            Position = pos;
            Cost = cost;
            Score = score;
            Predecessor = pred;
        }

        //checks to see if search nodes represent the same grid position 
        public override bool Equals(object obj)
        {
            if (obj is SearchNode other)
            {
                return Position.Row == other.Position.Row && Position.Col == other.Position.Col;

            }
            return false;
        }
    }

        public class PathHelper
        {

        //builds the path from the start to the goal
            public static LinkedList<Coord> BuildPathList(SearchNode? goal)
            {
                LinkedList<Coord> path = new LinkedList<Coord>();

            SearchNode node = goal;
                while (node != null)
                {
                    path.PushFront(node.Position);
                    node = node.Predecessor;
                }
                return path;
            }
       
        }
    }

