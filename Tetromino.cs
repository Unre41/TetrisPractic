namespace TetrisPractic
{
    public class Tetromino
    {
        public int[,] Shape { get; private set; }
        public int X { get; set; }
        public int Y { get; set; }

        public Tetromino(int[,] shape)
        {
            Shape = shape;
            X = 3;
            Y = 0;
        }

        public void Rotate()
        {
            int rows = Shape.GetLength(0);
            int cols = Shape.GetLength(1);
            int[,] rotated = new int[cols, rows];

            for (int y = 0; y < rows; y++)
            {
                for (int x = 0; x < cols; x++)
                {
                    rotated[x, rows - y - 1] = Shape[y, x];
                }
            }
            Shape = rotated;
        }

    }
}
