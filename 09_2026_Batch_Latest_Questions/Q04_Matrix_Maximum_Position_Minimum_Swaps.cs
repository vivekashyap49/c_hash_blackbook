// Q04 - Matrix Maximum Element: Position and Minimum Swaps
// Blackbook: 2026 Batch Latest Questions, Question 4.
//
// Each move shifts the maximum element by exactly one cell:
// up, down, left, or right.
//
// The minimum number of moves is its Manhattan distance from the center.
//
// Input:
// rows cols
// Then rows * cols matrix values.
//
// Output:
// minimumMoves (originalRow,originalColumn)
//
// Positions are 0-based, as in the Blackbook example.
//
// Example:
// Input:
// 3 3
// 10 5 7
// 11 6 1
// 4 3 2
// Output:
// 1 (1,0)

using System;

class Program
{
    static void Main()
    {
        string[] input = Console.In.ReadToEnd().Split(
            new char[] { ' ', '\n', '\r', '\t' },
            StringSplitOptions.RemoveEmptyEntries);

        int index = 0;
        int rows, columns;

        if (input.Length < 2 ||
            !int.TryParse(input[index++], out rows) ||
            !int.TryParse(input[index++], out columns) ||
            rows <= 0 || columns <= 0)
        {
            Console.WriteLine("INVALID INPUT");
            return;
        }

        long requiredValues = (long)rows * columns;

        if (requiredValues > input.Length - index)
        {
            Console.WriteLine("INVALID INPUT");
            return;
        }

        long maximumValue = long.MinValue;
        int maximumRow = 0;
        int maximumColumn = 0;

        for (int row = 0; row < rows; row++)
        {
            for (int column = 0; column < columns; column++)
            {
                long value;

                if (!long.TryParse(input[index++], out value))
                {
                    Console.WriteLine("INVALID INPUT");
                    return;
                }

                // Use >, not >=, so the first maximum in row-major order
                // is selected when the maximum value appears more than once.
                if (value > maximumValue)
                {
                    maximumValue = value;
                    maximumRow = row;
                    maximumColumn = column;
                }
            }
        }

        int centerRow = rows / 2;
        int centerColumn = columns / 2;

        int minimumMoves =
            Math.Abs(maximumRow - centerRow) +
            Math.Abs(maximumColumn - centerColumn);

        Console.WriteLine(
            minimumMoves + " (" + maximumRow + "," + maximumColumn + ")");

        // Time Complexity: O(rows * columns)
        // Extra Space: O(1), excluding input tokens.
    }
}
