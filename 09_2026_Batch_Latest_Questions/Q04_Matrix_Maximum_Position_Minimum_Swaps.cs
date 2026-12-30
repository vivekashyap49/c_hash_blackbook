using System;

// Input: rows cols, then matrix values. Print moves and first maximum's 0-based position.
class Solution
{
    static void Main(string[] args)
    {
        string[] input = Console.In.ReadToEnd().Split(
            (char[])null, StringSplitOptions.RemoveEmptyEntries);

        if (input.Length < 2 || !int.TryParse(input[0], out int rows) ||
            !int.TryParse(input[1], out int cols) ||
            rows <= 0 || cols <= 0 || (long)rows * cols > input.Length - 2)
        {
            Console.WriteLine("INVALID INPUT");
            return;
        }

        long max = long.MinValue;
        int r = 0;
        int c = 0;
        int index = 2;

        for (int i = 0; i < rows; i++)
        {
            for (int j = 0; j < cols; j++)
            {
                if (!long.TryParse(input[index++], out long value))
                {
                    Console.WriteLine("INVALID INPUT");
                    return;
                }

                if (value > max)
                {
                    max = value;
                    r = i;
                    c = j;
                }
            }
        }

        // Each move shifts the element one cell toward the center.
        int moves = Math.Abs(r - rows / 2) + Math.Abs(c - cols / 2);

        Console.WriteLine(moves + " (" + r + "," + c + ")");
    }
}

// Time: O(rows*cols); extra algorithm space: O(1).
