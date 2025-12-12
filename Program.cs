using System.Drawing;
using System.IO.Enumeration;
using System.Reflection;

namespace pathFinderAssesment
{
    internal class Program
    {
        //the main method handles the loading the map and algorithm the user selects 
        static void Main(string[] args)
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("Enter map name?:");
                string filename = Console.ReadLine();

                if (filename.ToLower() == "exit")
                {
                    break;
                }

                int[,] map;
                Coord start;
                Coord goal;

                //saves data into varibles
                ReadMap(filename, out map, out start, out goal);


                Console.WriteLine("chose 1 for BFS or 2 for DFS");
                string choice = Console.ReadLine();

                Algorithms algo = Algorithms.BreadthFirst;
                if (choice == "2") algo = Algorithms.DepthFirst;

                //using the factory to get the correct algorithm
                IPathFinder myPathFinder = PathFinderFactory.NewPathFinder(algo);
                LinkedList<Coord> path = new LinkedList<Coord>();

                myPathFinder.FindPath(map, start, goal, ref path);

                DisplayMap(map, path);

                if (!path.IsEmpty())
                {
                    SavePathToFile(filename, algo, path);
                }
                else
                {
                    Console.WriteLine("No path found");
                }

                Console.WriteLine("Press any key to load the next map");
                Console.ReadKey();
            }

        }

//translates text file into 2d grid
        private static void ReadMap(string filename,out int[,] map, out Coord start, out Coord goal)
        {
            string[] lines = System.IO.File.ReadAllLines(filename);

            //takes the first 2 numbers and splits them into rows and columns
            string[] dimensions = lines[0].Split(' ');
            int rows = int.Parse(dimensions[0]);
            int cols = int.Parse(dimensions[1]);

            map = new int[rows, cols];

            //reads seconds line of the file and saves it as the start coordinate
            string[] startParts = lines[1].Split(' ');
            start = new Coord(int.Parse(startParts[0]), int.Parse(startParts[1]));

            ////reads third line of the file and saves it as the start coordinate
            string[] goalParts = lines[2].Split(' ');
            goal = new Coord(int.Parse(goalParts[0]), int.Parse(goalParts[1]));

            for(int r = 0; r < rows; r++)
            {
                string currentLine = lines[3 + r];
                string[] parts = currentLine.Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
                for (int c = 0; c < cols; c++)
                {
                    map[r, c] = int.Parse(parts[c]);
                }
            }
        }

        //draws map in console
        private static void DisplayMap(int[,] map, LinkedList<Coord> path)
        {
            int rows = map.GetLength(0);
            int cols = map.GetLength(1);
            Console.WriteLine($"map{rows}x{cols}");

            for(int r = 0; r < rows; r++)
            {
                for (int c = 0; c < cols; c++)
                {
                    Coord current = new Coord(r, c);
                    if(path != null && path.Contains(current))
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.Write("* ");
                    }

                    else
                    {
                        switch (map[r, c])
                        {
                            case 0:
                                Console.ForegroundColor = ConsoleColor.White;
                                Console.Write("X ");
                                break;
                            default:
                                Console.ForegroundColor = ConsoleColor.Gray;
                                Console.Write(". ");
                                break;
                        }
                    }
                }
                Console.ResetColor();
                Console.WriteLine();
            }
        }

        //save path to to a file on the users computer 
        private static void SavePathToFile(string mapName, Algorithms algo, LinkedList<Coord> path)
        {
            string filename = $"{mapName}Path{algo}.txt";

            using(System.IO.StreamWriter file = new System.IO.StreamWriter(filename))
            {
                while (!path.IsEmpty())
                {
                    Coord c;
                    path.PopFront(out c);
                    file.WriteLine($"{c.Row} {c.Col}");

                }
            }

            Console.WriteLine($"path saved to : {filename}");
        }





    }
}

//This assignment used generative AI in the following ways for the purposes of completing the assignment (choose 1 to 5 of the following): research, editing.
