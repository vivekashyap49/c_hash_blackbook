// Q20 - Reverse an Array In Place
// Input: n, followed by n integers.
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
        int left = 0;
        int right = n - 1;

        while (left < right)
        {
            int temporary = numbers[left];
            numbers[left] = numbers[right];
            numbers[right] = temporary;
            left++;
            right--;
        }

        // Time: O(n). Extra space: O(1), excluding the input array.
        Console.WriteLine(string.Join(" ", numbers));
    }
}
