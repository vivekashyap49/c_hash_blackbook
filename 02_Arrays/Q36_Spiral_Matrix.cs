// Q36 - Print a Matrix in Spiral Order
// Input: rows, columns, followed by rows * columns values in row-major order.
// Prints only the answer for online-judge compatibility.

using System;
using System.Collections.Generic;

class Solution
{
    static void Main(string[] args)
    {
        string[] input = Console.In.ReadToEnd().Split(
            (char[])null, StringSplitOptions.RemoveEmptyEntries);
        int inputIndex = 0;

        int rows = int.Parse(input[inputIndex++]);
        int columns = int.Parse(input[inputIndex++]);

        if (rows < 0 || columns < 0)
        {
            Console.WriteLine("INVALID INPUT");
            return;
        }

        int[,] matrix = new int[rows, columns];

        for (int row = 0; row < rows; row++)
        {
            for (int column = 0; column < columns; column++)
                matrix[row, column] = int.Parse(input[inputIndex++]);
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
