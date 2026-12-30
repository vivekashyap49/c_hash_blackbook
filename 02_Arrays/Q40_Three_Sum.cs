// Q40 - Three Sum (Triplets with Sum Zero)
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
        Array.Sort(numbers);
        bool foundTriplet = false;

        for (int i = 0; i < n - 2; i++)
        {
            // Skip duplicate first values.
            if (i > 0 && numbers[i] == numbers[i - 1])
                continue;

            int left = i + 1;
            int right = n - 1;

            while (left < right)
            {
                long sum = (long)numbers[i] + numbers[left] + numbers[right];

                if (sum == 0)
                {
                    // Print each unique triplet immediately.
                    Console.WriteLine(numbers[i] + " " + numbers[left] + " " + numbers[right]);
                    foundTriplet = true;
                    left++;
                    right--;

                    // Skip duplicate values so each triplet appears only once.
                    while (left < right && numbers[left] == numbers[left - 1])
                        left++;

                    while (left < right && numbers[right] == numbers[right + 1])
                        right--;
                }
                else if (sum < 0)
                {
                    left++;
                }
                else
                {
                    right--;
                }
            }
        }

        // Each triplet is printed on its own line.
        // Preserve the empty-line output when no triplet exists.
        if (!foundTriplet)
            Console.WriteLine();

        // Time: O(n * n) after sorting. Extra space: O(1) for the scan,
        // excluding input and the sorting implementation's working space.
    }
}
