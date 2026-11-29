using System;

class Program
{
    static void Main()
    {
        // Every row must have the same number of characters.
        string[] maze =
        {
            "***************",
            "*-----*-------*",
            "*****-*-*****-*",
            "*-----*-----*-*",
            "*-*********-*-*",
            "*-*---------*-*",
            "*-*-*********-*",
            "*-----------e-*",
            "***************"
        };

        // The player starts at column 1, row 1.
        int playerX = 1;
        int playerY = 1;

        while (true)
        {
            Console.Clear();
            Console.WriteLine("MAZE GAME");
            Console.WriteLine("* = wall | - = free space | e = exit | @ = player");
            Console.WriteLine("Move: Arrow keys or WASD | Quit: Esc\n");

            // Display the maze and the player's current position.
            for (int row = 0; row < maze.Length; row++)
            {
                for (int col = 0; col < maze[row].Length; col++)
                {
                    if (col == playerX && row == playerY)
                        Console.Write('@');
                    else
                        Console.Write(maze[row][col]);
                }

                Console.WriteLine();
            }

            // Check whether the player has reached the exit.
            if (maze[playerY][playerX] == 'e')
            {
                Console.WriteLine("\nYou escaped! You win!");
                Console.WriteLine("Press any key to close.");
                Console.ReadKey(true);
                break;
            }

            ConsoleKey key = Console.ReadKey(true).Key;

            int nextX = playerX;
            int nextY = playerY;

            switch (key)
            {
                case ConsoleKey.UpArrow:
                case ConsoleKey.W:
                    nextY--;
                    break;

                case ConsoleKey.DownArrow:
                case ConsoleKey.S:
                    nextY++;
                    break;

                case ConsoleKey.LeftArrow:
                case ConsoleKey.A:
                    nextX--;
                    break;

                case ConsoleKey.RightArrow:
                case ConsoleKey.D:
                    nextX++;
                    break;

                case ConsoleKey.Escape:
                    return;
            }

            // Move only if the destination is inside the maze
            // and is not a wall.
            if (nextY >= 0 && nextY < maze.Length &&
                nextX >= 0 && nextX < maze[nextY].Length &&
                maze[nextY][nextX] != '*')
            {
                playerX = nextX;
                playerY = nextY;
            }
        }
    }
}