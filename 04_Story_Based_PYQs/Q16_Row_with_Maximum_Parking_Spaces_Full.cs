// Q16 - Row With Maximum Full Parking Spaces
// Input:
// R C
// R * C matrix values (only 0 or 1).
// Output: 1-based row number containing the maximum number of 1s.
// If rows tie, the first row is selected.

using System;

class Program
{
    static string[] tokens = new string[0];
    static int tokenIndex = 0;

    static string ReadToken()
    {
        while (tokenIndex >= tokens.Length)
        {
            string line = Console.ReadLine();
            if (line == null)
                return "";

            tokens = line.Split(new char[] { ' ', '\t' },
                StringSplitOptions.RemoveEmptyEntries);
            tokenIndex = 0;
        }

        return tokens[tokenIndex++];
    }

    static void Main()
    {
        int rows, columns;

        if (!int.TryParse(ReadToken(), out rows) ||
            !int.TryParse(ReadToken(), out columns) ||
            rows <= 0 || columns <= 0)
        {
            Console.WriteLine("INVALID INPUT");
            return;
        }

        int bestRow = 1;
        int maximumOnes = -1;

        for (int i = 0; i < rows; i++)
        {
            int onesInCurrentRow = 0;

            for (int j = 0; j < columns; j++)
            {
                int value;
                if (!int.TryParse(ReadToken(), out value) ||
                    (value != 0 && value != 1))
                {
                    Console.WriteLine("INVALID INPUT");
                    return;
                }

                if (value == 1)
                    onesInCurrentRow++;
            }

            if (onesInCurrentRow > maximumOnes)
            {
                maximumOnes = onesInCurrentRow;
                bestRow = i + 1;
            }
        }

        Console.WriteLine(bestRow);

        // Time Complexity: O(R * C)
        // Extra Space: O(1); the matrix is processed row by row.
    }
}
