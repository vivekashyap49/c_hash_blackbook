// Q38 - Rotate an N x N Matrix by 90 Degrees Clockwise
// Input: n, followed by n * n matrix values in row-major order.
// Prints only the answer for online-judge compatibility.

using System;

class Solution
{
    static void Main(string[] args)
    {
        string[] input = Console.In.ReadToEnd().Split(
            (char[])null, StringSplitOptions.RemoveEmptyEntries);
        int inputIndex = 0;

        int n = int.Parse(input[inputIndex++]);
        if (n < 0) { Console.WriteLine("INVALID INPUT"); return; }

        int[,] matrix = new int[n, n];

        for (int row = 0; row < n; row++)
        {
            for (int column = 0; column < n; column++)
                matrix[row, column] = int.Parse(input[inputIndex++]);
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
