// Q41 - Sort an Array of 0s, 1s and 2s
// Input: n, followed by n values; every value must be 0, 1 or 2.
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

        for (int i = 0; i < n; i++)
        {
            if (numbers[i] != 0 && numbers[i] != 1 && numbers[i] != 2)
            {
                Console.WriteLine("INVALID INPUT");
                return;
            }
        }

        int low = 0;
        int middle = 0;
        int high = n - 1;

        // Dutch National Flag algorithm.
        while (middle <= high)
        {
            if (numbers[middle] == 0)
            {
                int temporary = numbers[low];
                numbers[low] = numbers[middle];
                numbers[middle] = temporary;
                low++;
                middle++;
            }
            else if (numbers[middle] == 1)
            {
                middle++;
            }
            else
            {
                int temporary = numbers[middle];
                numbers[middle] = numbers[high];
                numbers[high] = temporary;
                high--;
                // Check the swapped value before moving middle.
            }
        }

        // Time: O(n). Extra space: O(1), excluding the input array.
        Console.WriteLine(string.Join(" ", numbers));
    }
}
