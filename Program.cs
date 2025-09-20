namespace MineSweeper
{
    internal class Program
    {
        static void Main()
        {
            {
                string[][] map = 
                {
                    new [] { "*", ".", ".", "." },
                    new [] { ".", ".", ".", "." },
                    new [] { ".", "*", ".", "." },
                    new [] { ".", ".", ".", "." },
                    new [] { ".", ".", "*", "." }
                };

                int height = map.Length;
                int width = map[0].Length;

                string[][] mapReport = new string[height][];
                for (int i = 0; i < height; i++)
                {
                    mapReport[i] = new string[width];
                }

                for (int y = 0; y < height; y++)
                {
                    for (int x = 0; x < width; x++)
                    {
                        if (map[y][x] == "*")
                        {
                            mapReport[y][x] = "*";
                        }
                        else
                        {
                            int count = 0;
                            for (int dy = -1; dy <= 1; dy++)
                            {
                                for (int dx = -1; dx <= 1; dx++)
                                {
                                    if (dy == 0 && dx == 0) continue;
                                    int ny = y + dy, nx = x + dx;
                                    if (ny >= 0 && ny < height && nx >= 0 && nx < width)
                                    {
                                        if (map[ny][nx] == "*") count++;
                                    }
                                }
                            }
                            mapReport[y][x] = count.ToString();
                        }
                    }
                }
                for (int y = 0; y < height; y++)
                {
                    for (int x = 0; x < width; x++)
                    {
                        Console.Write(mapReport[y][x]);
                    }
                    Console.WriteLine();
                }
            }
        }
    }
}
