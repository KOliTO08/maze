using System;
using System.Collections.Generic;
using System.Text;

// Играем лабиринта с клавиатурата (стрелки / WASD), а логиката с рекурсия и
// backtracking от Практическо задание № 2 намира ВСИЧКИ пътища от текущата позиция.
//   '*' = стена, '-' = свободна клетка, 'e' = изход, '@' = играчът
// H = подсказка (най-краткият път), P = списък с всички пътища, R = рестарт, Esc = изход.
class Program
{
    // Посоки в реда: надясно, надолу, наляво, нагоре.
    static readonly int[] dRow = { 0, 1, 0, -1 };
    static readonly int[] dCol = { 1, 0, -1, 0 };
    static readonly char[] dName = { 'R', 'D', 'L', 'U' };

    static char[][] maze = Array.Empty<char[]>();
    static bool[,] visited = new bool[0, 0];                 // посетени клетки в ТЕКУЩИЯ път
    static List<char> path = new List<char>();               // текущият път (R, D, L, U)
    static List<string> allPaths = new List<string>();       // всички намерени пътища
    static long calls = 0;                                   // брой рекурсивни извиквания
    static int maxDepth = 0;                                 // максимална дълбочина на рекурсията

    static readonly Random rng = new Random();

    // Генерира случаен лабиринт (rows и cols трябва да са нечетни).
    // Използва същия рекурсивен backtracking: "къпе" проходи през стените.
    static char[][] GenerateMaze(int rows, int cols)
    {
        // Размерите винаги са нечетни, иначе изходът може да попадне в стена.
        if (rows % 2 == 0) rows++;
        if (cols % 2 == 0) cols++;

        while (true)
        {
            char[][] m = new char[rows][];
            for (int r = 0; r < rows; r++)
                m[r] = new string('*', cols).ToCharArray();

            Carve(m, 1, 1);

            // Старт (0, 0), свързан с лабиринта през (1, 0).
            m[0][0] = '-';
            m[1][0] = '-';

            // Няколко случайни отвора за повече от един път.
            for (int i = 0; i < 4; i++)
            {
                int r = rng.Next(1, rows - 1);
                int c = rng.Next(1, cols - 1);
                if (m[r][c] == '*') m[r][c] = '-';
            }

            // Изход в долния десен ъгъл.
            m[rows - 2][cols - 2] = 'e';

            // Връщаме лабиринта само ако има път от (0, 0) до изхода.
            if (IsSolvable(m))
                return m;
        }
    }

    // Проверка с обхождане: има ли път от (0, 0) до 'e'.
    static bool IsSolvable(char[][] m)
    {
        bool[,] seen = new bool[m.Length, m[0].Length];
        Queue<(int, int)> queue = new Queue<(int, int)>();
        queue.Enqueue((0, 0));
        seen[0, 0] = true;

        while (queue.Count > 0)
        {
            (int row, int col) = queue.Dequeue();
            if (m[row][col] == 'e') return true;

            for (int d = 0; d < 4; d++)
            {
                int nr = row + dRow[d];
                int nc = col + dCol[d];
                if (nr >= 0 && nr < m.Length && nc >= 0 && nc < m[0].Length &&
                    m[nr][nc] != '*' && !seen[nr, nc])
                {
                    seen[nr, nc] = true;
                    queue.Enqueue((nr, nc));
                }
            }
        }
        return false;
    }

    // Рекурсивно "къпене" на проходи (стъпки по 2 клетки) с връщане назад.
    static void Carve(char[][] m, int row, int col)
    {
        m[row][col] = '-';

        int[] order = { 0, 1, 2, 3 };
        for (int i = order.Length - 1; i > 0; i--)        // разбъркване на посоките
        {
            int j = rng.Next(i + 1);
            (order[i], order[j]) = (order[j], order[i]);
        }

        foreach (int d in order)
        {
            int nr = row + dRow[d] * 2;
            int nc = col + dCol[d] * 2;
            if (nr > 0 && nr < m.Length - 1 && nc > 0 && nc < m[0].Length - 1 && m[nr][nc] == '*')
            {
                m[row + dRow[d]][col + dCol[d]] = '-';     // чупим стената между тях
                Carve(m, nr, nc);                          // рекурсия; връщането е backtrack
            }
        }
    }

    static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;

        // Лабиринтът започва от (0, 0), както изисква заданието.

        int rows = 0, cols = 0;
        while (true)
        {
            Console.Write("Въведете брой редове и колони (нечетни, напр. 9 15): ");
            string[]? input = Console.ReadLine()?.Split(' ', StringSplitOptions.RemoveEmptyEntries);

            if (input != null && input.Length == 2 &&
                int.TryParse(input[0], out rows) && int.TryParse(input[1], out cols) &&
                rows >= 5 && cols >= 5 && rows <= 31 && cols <= 51)
            {
                // Четните размери се правят нечетни, за да работи генераторът.
                if (rows % 2 == 0) rows++;
                if (cols % 2 == 0) cols++;
                break;
            }

            Console.WriteLine("Невалиден вход. Редове и колони: от 5 до 31 и от 5 до 51.");
        }

        maze = GenerateMaze(rows, cols);

        int playerRow = 0, playerCol = 0;      // старт (0, 0)
        int moves = 0;
        HashSet<(int, int)> hint = new HashSet<(int, int)>();
        string message = "";

        while (true)
        {
            Draw(playerRow, playerCol, hint, moves, message);
            message = "";

            // Победа?
            if (maze[playerRow][playerCol] == 'e')
            {
                Console.WriteLine($"\nИзбяга! Победа за {moves} хода!");
                Console.WriteLine("Натисни произволен клавиш за изход.");
                Console.ReadKey(true);
                return;
            }

            ConsoleKey key = Console.ReadKey(true).Key;
            int nextRow = playerRow, nextCol = playerCol;

            switch (key)
            {
                case ConsoleKey.UpArrow:
                case ConsoleKey.W: nextRow--; break;
                case ConsoleKey.DownArrow:
                case ConsoleKey.S: nextRow++; break;
                case ConsoleKey.LeftArrow:
                case ConsoleKey.A: nextCol--; break;
                case ConsoleKey.RightArrow:
                case ConsoleKey.D: nextCol++; break;

                case ConsoleKey.H:
                    // Backtracking от текущата позиция; показваме най-краткия път.
                    FindAllPaths(playerRow, playerCol);
                    if (allPaths.Count == 0)
                    {
                        hint.Clear();
                        message = "Няма път до изхода от тук.";
                    }
                    else
                    {
                        string shortest = ShortestPath();
                        hint = PathToCells(playerRow, playerCol, shortest);
                        message = $"Най-кратък път: {shortest} ({shortest.Replace(" ", "").Length} стъпки)";
                    }
                    continue;

                case ConsoleKey.P:
                    FindAllPaths(playerRow, playerCol);
                    Console.WriteLine();
                    if (allPaths.Count == 0)
                        Console.WriteLine("Няма път до изхода от тук.");
                    else
                    {
                        Console.WriteLine($"Намерени пътища: {allPaths.Count}");
                        for (int i = 0; i < allPaths.Count; i++)
                            Console.WriteLine($"{i + 1}: {allPaths[i]}");
                    }
                    Console.WriteLine($"Рекурсивни извиквания: {calls}, максимална дълбочина: {maxDepth}");
                    Console.WriteLine("Натисни произволен клавиш за връщане в играта.");
                    Console.ReadKey(true);
                    continue;

                case ConsoleKey.Escape:
                    return;

                default:
                    continue;
            }

            // Движим се само ако клетката е в лабиринта и не е стена.
            if (nextRow >= 0 && nextRow < maze.Length &&
                nextCol >= 0 && nextCol < maze[nextRow].Length &&
                maze[nextRow][nextCol] != '*')
            {
                playerRow = nextRow;
                playerCol = nextCol;
                moves++;
                hint.Clear();   // подсказката вече не важи
            }
        }
    }

    // Рисува лабиринта; клетките от подсказката са означени с '.'.
    static void Draw(int playerRow, int playerCol, HashSet<(int, int)> hint, int moves, string message)
    {
        Console.Clear();
        Console.WriteLine("MAZE GAME");
        Console.WriteLine("* = стена | - = свободно | e = изход | @ = ти | . = подсказка");
        Console.WriteLine("Движение: стрелки или WASD | H = подсказка | P = всички пътища | Esc = изход");
        Console.WriteLine($"Ходове: {moves}\n");

        for (int row = 0; row < maze.Length; row++)
        {
            for (int col = 0; col < maze[row].Length; col++)
            {
                if (row == playerRow && col == playerCol) Console.Write('@');
                else if (hint.Contains((row, col)) && maze[row][col] != 'e') Console.Write('.');
                else Console.Write(maze[row][col]);
            }
            Console.WriteLine();
        }

        if (message != "") Console.WriteLine("\n" + message);
    }

    // Подготвя състоянието и стартира рекурсията от дадена позиция.
    static void FindAllPaths(int startRow, int startCol)
    {
        visited = new bool[maze.Length, maze[0].Length];
        path.Clear();
        allPaths.Clear();
        calls = 0;
        maxDepth = 0;
        Solve(startRow, startCol, 1);
    }

    // Рекурсивна функция с връщане назад (backtracking).
    static void Solve(int row, int col, int depth)
    {
        calls++;
        if (depth > maxDepth) maxDepth = depth;

        // Базов случай: извън лабиринта, стена или вече посетена клетка.
        if (row < 0 || row >= maze.Length || col < 0 || col >= maze[row].Length)
            return;
        if (maze[row][col] == '*' || visited[row, col])
            return;

        // Базов случай: достигнат изход -> запомняме пътя.
        if (maze[row][col] == 'e')
        {
            allPaths.Add(path.Count == 0 ? "(вече си на изхода)" : string.Join(" ", path));
            return;
        }

        visited[row, col] = true;                         // маркиране

        for (int d = 0; d < 4; d++)
        {
            path.Add(dName[d]);                           // стъпка напред
            Solve(row + dRow[d], col + dCol[d], depth + 1);
            path.RemoveAt(path.Count - 1);                // стъпка назад (backtrack)
        }

        visited[row, col] = false;                        // размаркиране
    }

    // Най-краткият от намерените пътища.
    static string ShortestPath()
    {
        string best = allPaths[0];
        foreach (string p in allPaths)
            if (p.Length < best.Length) best = p;
        return best;
    }

    // Превръща низ от посоки (напр. "R D D") в множество от клетки.
    static HashSet<(int, int)> PathToCells(int row, int col, string directions)
    {
        HashSet<(int, int)> cells = new HashSet<(int, int)>();
        foreach (char c in directions)
        {
            int d = Array.IndexOf(dName, c);
            if (d < 0) continue;                          // пропуска интервали и текст
            row += dRow[d];
            col += dCol[d];
            cells.Add((row, col));
        }
        return cells;
    }
}

/*
 * ТЕОРИЯ
 * Рекурсията е функция, която извиква сама себе си за по-малка подзадача до
 * базов случай. При backtracking опитваме всяка посока (R, D, L, U); при стена,
 * край на лабиринта или посетена клетка се връщаме стъпка назад - махаме
 * последната посока от пътя и размаркираме клетката, така че да се обходят
 * всички възможни пътища.
 *
 * СЛОЖНОСТ (N = редове * колони)
 * Време: експоненциална в най-лошия случай (до O(4^N) като груба горна граница).
 * Памет: O(N) - дълбочина на стека, масив visited и текущ път.
 */
