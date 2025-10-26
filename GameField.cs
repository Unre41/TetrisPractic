namespace TetrisPractic
{
    public class GameField
    {
        public int Width { get; }
        public int Height { get; }
        public int[,] Field { get; }

        public GameField(int width, int height)
        {
            Width = width;
            Height = height;
            Field = new int[height, width];
        }

        public bool IsValidPosition(Tetromino t, int newX, int newY)
        {
            int rows = t.Shape.GetLength(0);
            int cols = t.Shape.GetLength(1);

            for (int y = 0; y < rows; y++)
                for (int x = 0; x < cols; x++)
                    if (t.Shape[y, x] == 1)
                    {
                        int fx = newX + x;
                        int fy = newY + y;
                        if (fx < 0 || fx >= Width || fy < 0 || fy >= Height)
                            return false;
                        if (Field[fy, fx] == 1)
                            return false;
                    }

            return true;
        }

        public void PlaceTetromino(Tetromino tetromino)
        {
            for (int y = 0; y < tetromino.Shape.GetLength(0); y++)
            {
                for (int x = 0; x < tetromino.Shape.GetLength(1); x++)
                {
                    if (tetromino.Shape[y, x] == 1)
                    {
                        Field[tetromino.Y + y, tetromino.X + x] = 1;
                    }
                }
            }
        }

        public void ClearLines()
        {
            for (int y = Height - 1; y >= 0; y--)
            {
                bool fullLine = true;
                for (int x = 0; x < Width; x++)
                {
                    if (Field[y, x] == 0)
                    {
                        fullLine = false;
                        break;
                    }
                }
                if (fullLine)
                {
                    for (int row = y; row > 0; row--)
                    {
                        for (int col = 0; col < Width; col++)
                        {
                            Field[row, col] = Field[row - 1, col];
                        }
                    }
                    for (int col = 0; col < Width; col++)
                        Field[0, col] = 0;

                    y++;
                }
            }
        }

        public void Draw()
        {
            Console.Clear();
            for (int y = 0; y < Height; y++)
            {
                for (int x = 0; x < Width; x++)
                {
                    Console.Write(Field[y, x] == 1 ? "█" : " ");
                }
                Console.WriteLine();
            }
        }
    }
}
