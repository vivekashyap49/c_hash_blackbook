// Q38 - Rotate an N x N Matrix by 90 Degrees Clockwise
// Input: n, followed by n * n matrix values in row-major order.
// Prints only the answer for online-judge compatibility.

using System;
using System.Collections.Generic;

class Program
{
    // Reads integers separated by spaces or new lines.
    static string[] inputTokens = new string[0];
    static int tokenIndex = 0;

    static int ReadInt()
    {
        while (tokenIndex >= inputTokens.Length)
        {
            string line = Console.ReadLine();
            if (line == null)
                throw new InvalidOperationException("Not enough input was provided.");

            inputTokens = line.Split(new char[] { ' ', '\t' },
                StringSplitOptions.RemoveEmptyEntries);
            tokenIndex = 0;
        }

        int value = int.Parse(inputTokens[tokenIndex]);
        tokenIndex++;
        return value;
    }

    static int[] ReadArray(int size)
    {
        int[] array = new int[size];
        for (int i = 0; i < size; i++)
            array[i] = ReadInt();
        return array;
    }

    static void PrintArray(int[] array)
    {
        Console.WriteLine(string.Join(" ", array));
    }

    static void Main()
    {
        int n = ReadInt();
        if (n < 0) { Console.WriteLine("INVALID INPUT"); return; }

        int[,] matrix = new int[n, n];

        for (int row = 0; row < n; row++)
        {
            for (int column = 0; column < n; column++)
                matrix[row, column] = ReadInt();
        }

        // Step 1: Transpose the matrix.
        for (int row = 0; row < n; row++)
        {
            for (int column = row + 1; column < n; column++)
            {
                int temporary = matrix[row, column];
                matrix[row, column] = matrix[column, row];
                matrix[column, row] = temporary;
            }
        }

        // Step 2: Reverse every row.
        for (int row = 0; row < n; row++)
        {
            int left = 0;
            int right = n - 1;

            while (left < right)
            {
                int temporary = matrix[row, left];
                matrix[row, left] = matrix[row, right];
                matrix[row, right] = temporary;
                left++;
                right--;
            }
        }

        // Print the rotated matrix row by row.
        for (int row = 0; row < n; row++)
        {
            for (int column = 0; column < n; column++)
            {
                if (column > 0)
                    Console.Write(" ");
                Console.Write(matrix[row, column]);
            }
            Console.WriteLine();
        }

        // Time: O(n * n). Extra space: O(1), excluding the input matrix.
    }
}
