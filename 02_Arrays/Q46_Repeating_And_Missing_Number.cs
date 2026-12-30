// Q46 - Find the Repeating and Missing Number
// Input: n, followed by n integers in the range 1 to n.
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

        int[] numbers = new int[n];
        for (int readIndex = 0; readIndex < numbers.Length; readIndex++)
            numbers[readIndex] = int.Parse(input[inputIndex++]);
        int[] frequency = new int[n + 1];
        bool validInput = true;

        for (int i = 0; i < n; i++)
        {
            if (numbers[i] < 1 || numbers[i] > n)
            {
                validInput = false;
                break;
            }

            frequency[numbers[i]]++;
        }

        if (!validInput)
        {
            Console.WriteLine("INVALID INPUT");
            return;
        }

        int repeating = -1;
        int missing = -1;

        for (int value = 1; value <= n; value++)
        {
            if (frequency[value] == 2)
                repeating = value;
            else if (frequency[value] == 0)
                missing = value;
        }

        // Required order: repeating number first, missing number second.
        // Time: O(n). Extra space: O(n).
        Console.WriteLine(repeating + " " + missing);
    }
}
