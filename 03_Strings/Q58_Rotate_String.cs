// Q58 - Rotate String
// Input:
// First line: string s.
// Second line: string goal.
// Output: true if some left rotations of s can produce goal.
//
// A left rotation moves the first character to the end.
// Example: abcde -> bcdea -> cdeab.

using System;

class Program
{
    static void Main()
    {
        string s = Console.ReadLine();
        string goal = Console.ReadLine();

        if (s == null)
            s = "";

        if (goal == null)
            goal = "";

        bool canRotate = false;

        if (s.Length == goal.Length)
        {
            // Every rotation of s is present inside the string s + s.
            string doubledString = s + s;

            if (doubledString.IndexOf(goal, StringComparison.Ordinal) >= 0)
                canRotate = true;
        }

        Console.WriteLine(canRotate ? "true" : "false");

        // Time Complexity: O(n^2) worst case for a straightforward substring search.
        // Extra Space: O(n) for creating s + s.
    }
}
