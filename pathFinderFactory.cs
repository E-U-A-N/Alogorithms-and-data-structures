using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace pathFinderAssesment
{
    public enum Algorithms { BreadthFirst, DepthFirst,HillClimbing}
    internal class PathFinderFactory
    {
        //this is here to return the alogrithm the user has selected
        public static IPathFinder NewPathFinder(Algorithms algorithms)
        {
            IPathFinder pathFinder = null;
            switch (algorithms)
            {
                case Algorithms.DepthFirst:
                    pathFinder = new DepthFirst();
                    break;

                default:
                    pathFinder = new BreadthFirst();
                    break;
            }
            return pathFinder;
        }
    }
}
