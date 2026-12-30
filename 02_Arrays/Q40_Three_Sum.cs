// Q40 - Three Sum (Triplets with Sum Zero)
// Input: n, followed by n integers.
// Prints only the answer for online-judge compatibility.

using System;

class Program
{
    // Reads integers separated by spaces or new lines.
    static string[] inputTokens = new string[0];
    static int tokenIndex = 0;

    static int ReadInt()
    {
        while (tokenIndex >= inputTokens.Length)
        {
            string line = Console.ReadLine();
            if (line == null)
                throw new InvalidOperationException("Not enough input was provided.");

            inputTokens = line.Split(new char[] { ' ', '\t' },
                StringSplitOptions.RemoveEmptyEntries);
            tokenIndex = 0;
        }

        int value = int.Parse(inputTokens[tokenIndex]);
        tokenIndex++;
        return value;
    }

    static int[] ReadArray(int size)
    {
        int[] array = new int[size];
        for (int i = 0; i < size; i++)
            array[i] = ReadInt();
        return array;
    }

    static void PrintArray(int[] array)
    {
        Console.WriteLine(string.Join(" ", array));
    }

    static void Main()
    {
        int n = ReadInt();
        if (n < 0) { Console.WriteLine("INVALID INPUT"); return; }

        int[] numbers = ReadArray(n);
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
