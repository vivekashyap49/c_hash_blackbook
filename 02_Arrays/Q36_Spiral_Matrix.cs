// Q36 - Print a Matrix in Spiral Order
// Input: rows, columns, followed by rows * columns values in row-major order.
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
        int rows = ReadInt();
        int columns = ReadInt();

        if (rows < 0 || columns < 0)
        {
            Console.WriteLine("INVALID INPUT");
            return;
        }

        int[,] matrix = new int[rows, columns];

        for (int row = 0; row < rows; row++)
        {
            for (int column = 0; column < columns; column++)
                matrix[row, column] = ReadInt();
        }

        List<int> spiralOrder = new List<int>();
        int top = 0;
        int bottom = rows - 1;
        int left = 0;
        int right = columns - 1;

        while (top <= bottom && left <= right)
        {
            // 1. Traverse the top row from left to right.
            for (int column = left; column <= right; column++)
                spiralOrder.Add(matrix[top, column]);
            top++;

            // 2. Traverse the right column from top to bottom.
            for (int row = top; row <= bottom; row++)
                spiralOrder.Add(matrix[row, right]);
            right--;

            // 3. Traverse the bottom row from right to left.
            if (top <= bottom)
            {
                for (int column = right; column >= left; column--)
                    spiralOrder.Add(matrix[bottom, column]);
                bottom--;
            }

            // 4. Traverse the left column from bottom to top.
            if (left <= right)
            {
                for (int row = bottom; row >= top; row--)
                    spiralOrder.Add(matrix[row, left]);
                left++;
            }
        }

        // Time: O(rows * columns). Extra space: O(rows * columns) for the result.
        Console.WriteLine(string.Join(" ", spiralOrder));
    }
}
