using TetrisPractic;

class Program
{
    static Random random = new Random();

    static int[][,] Tetrominoes = new int[][,]
    {
            new int[,] { {1,1,1,1} }, 
            new int[,] { {1,1}, {1,1} }, 
            new int[,] { {0,1,0}, {1,1,1} }, 
            new int[,] { {1,1,0}, {0,1,1} }, 
            new int[,] { {0,1,1}, {1,1,0} }, 
            new int[,] { {1,0,0}, {1,1,1} }, 
            new int[,] { {0,0,1}, {1,1,1} }  
    };

    static Tetromino GetRandomTetromino()
    {
        int index = random.Next(Tetrominoes.Length);
        return new Tetromino(Tetrominoes[index]);
    }

    static async Task Main()
    {
        Console.CursorVisible = false;
        GameField field = new GameField(10, 20);
        Tetromino current = GetRandomTetromino();

        int tickDelay = 200;
        bool gameOver = false;

        while (!gameOver)
        {
            if (Console.KeyAvailable)
            {
                var key = Console.ReadKey(true).Key;
                switch (key)
                {
                    case ConsoleKey.LeftArrow:
                        if (field.IsValidPosition(current, current.X - 1, current.Y)) current.X--;
                        break;
                    case ConsoleKey.RightArrow:
                        if (field.IsValidPosition(current, current.X + 1, current.Y)) current.X++;
                        break;
                    case ConsoleKey.DownArrow:
                        if (field.IsValidPosition(current, current.X, current.Y + 1)) current.Y++;
                        break;
                    case ConsoleKey.UpArrow:
                        current.Rotate();
                        if (!field.IsValidPosition(current, current.X, current.Y))
                            for (int i = 0; i < 3; i++) current.Rotate();
                        break;
                    case ConsoleKey.Spacebar:
                        while (field.IsValidPosition(current, current.X, current.Y + 1))
                            current.Y++;
                        break;
                }
            }

            if (field.IsValidPosition(current, current.X, current.Y + 1))
                current.Y++;
            else
            {
                field.PlaceTetromino(current);
                field.ClearLines();
                current = GetRandomTetromino();
                if (!field.IsValidPosition(current, current.X, current.Y))
                    gameOver = true;
            }

            field.Draw();
            DrawCurrentTetromino(field, current);

            await Task.Delay(tickDelay);
        }

        Console.SetCursorPosition(0, field.Height + 1);
        Console.WriteLine("Game Over! Press any key to exit.");
        Console.ReadKey();
    }

    static void DrawCurrentTetromino(GameField field, Tetromino t)
    {
        for (int y = 0; y < t.Shape.GetLength(0); y++)
            for (int x = 0; x < t.Shape.GetLength(1); x++)
                if (t.Shape[y, x] == 1)
                {
                    Console.SetCursorPosition(t.X + x, t.Y + y);
                    Console.Write("█");
                }
    }
}