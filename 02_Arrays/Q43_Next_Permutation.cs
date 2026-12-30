// Q43 - Next Permutation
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

        // Step 1: Find the first position from the right where order increases.
        int pivot = n - 2;
        while (pivot >= 0 && numbers[pivot] >= numbers[pivot + 1])
            pivot--;

        if (pivot >= 0)
        {
            // Step 2: Find the rightmost value greater than the pivot value.
            int nextGreater = n - 1;
            while (numbers[nextGreater] <= numbers[pivot])
                nextGreater--;

            // Step 3: Swap the pivot and the next greater value.
            int temporary = numbers[pivot];
            numbers[pivot] = numbers[nextGreater];
            numbers[nextGreater] = temporary;
        }

        // Step 4: Reverse the suffix to make it as small as possible.
        int left = pivot + 1;
        int right = n - 1;

        while (left < right)
        {
            int temporary = numbers[left];
            numbers[left] = numbers[right];
            numbers[right] = temporary;
            left++;
            right--;
        }

        // If no pivot exists, this reverses the last permutation to ascending order.
        // Time: O(n). Extra space: O(1), excluding the input array.
        Console.WriteLine(string.Join(" ", numbers));
    }
}
