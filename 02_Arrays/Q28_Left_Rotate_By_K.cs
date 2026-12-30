// Q28 - Left Rotate an Array by K Positions
// Input: n, n array integers, then non-negative k.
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
        int k = int.Parse(input[inputIndex++]);

        if (k < 0) { Console.WriteLine("INVALID INPUT"); return; }

        if (n > 0)
        {
            k = k % n;

            // Reverse the first k values.
            int left = 0;
            int right = k - 1;
            while (left < right)
            {
                int temporary = numbers[left];
                numbers[left] = numbers[right];
                numbers[right] = temporary;
                left++;
                right--;
            }

            // Reverse the remaining values.
            left = k;
            right = n - 1;
            while (left < right)
            {
                int temporary = numbers[left];
                numbers[left] = numbers[right];
                numbers[right] = temporary;
                left++;
                right--;
            }

            // Reverse the complete array.
            left = 0;
            right = n - 1;
            while (left < right)
            {
                int temporary = numbers[left];
                numbers[left] = numbers[right];
                numbers[right] = temporary;
                left++;
                right--;
            }
        }

        // Time: O(n). Extra space: O(1), excluding the input array.
        Console.WriteLine(string.Join(" ", numbers));
    }
}
