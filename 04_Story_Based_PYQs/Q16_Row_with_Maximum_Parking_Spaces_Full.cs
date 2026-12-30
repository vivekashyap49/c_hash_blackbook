using System;

// Input: rows, columns, then binary matrix entries.
class Solution
{
    static void Main(string[] args)
    {
        string[] input = Console.In.ReadToEnd().Split(
            (char[])null, StringSplitOptions.RemoveEmptyEntries);
        int rows = int.Parse(input[0]);
        int cols = int.Parse(input[1]);

        if (rows <= 0 || cols <= 0)
        {
            Console.WriteLine("INVALID INPUT");
            return;
        }

        int index = 2;
        int bestRow = 1;
        int max = -1;

        for (int i = 0; i < rows; i++)
        {
            int count = 0;

            for (int j = 0; j < cols; j++)
            {
                int value = int.Parse(input[index++]);
                if (value != 0 && value != 1)
                {
                    Console.WriteLine("INVALID INPUT");
                    return;
                }
                count += value;
            }

            if (count > max)
            {
                max = count;
                bestRow = i + 1;
            }
        }

        Console.WriteLine(bestRow);
    }
}

// Time: O(rows*cols); extra algorithm space: O(1).
