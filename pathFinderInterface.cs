using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace pathFinderAssesment

    //all the algorithms must have a method which uses these. This means we can treat all algorithms the same (polymorphism)
{
        interface IPathFinder
        {
            bool FindPath(int[,] map, Coord start, Coord goal, ref LinkedList<Coord> path);
        }
    }

