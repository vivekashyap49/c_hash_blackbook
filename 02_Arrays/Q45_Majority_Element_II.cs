// Q45 - Elements Appearing More Than N / 3 Times
// Input: n, followed by n integers.
// Prints only the answer for online-judge compatibility.

using System;
using System.Collections.Generic;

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
        int candidate1 = 0;
        int candidate2 = 0;
        int count1 = 0;
        int count2 = 0;

        // At most two different values can appear more than n / 3 times.
        for (int i = 0; i < n; i++)
        {
            int value = numbers[i];

            if (count1 > 0 && value == candidate1)
                count1++;
            else if (count2 > 0 && value == candidate2)
                count2++;
            else if (count1 == 0)
            {
                candidate1 = value;
                count1 = 1;
            }
            else if (count2 == 0)
            {
                candidate2 = value;
                count2 = 1;
            }
            else
            {
                count1--;
                count2--;
            }
        }

        // Verify both candidates.
        count1 = 0;
        count2 = 0;

        for (int i = 0; i < n; i++)
        {
            if (numbers[i] == candidate1)
                count1++;
            else if (numbers[i] == candidate2)
                count2++;
        }

        List<int> answer = new List<int>();

        if (count1 > n / 3)
            answer.Add(candidate1);

        if (count2 > n / 3 && candidate2 != candidate1)
            answer.Add(candidate2);

        answer.Sort();

        // Time: O(n). Extra space: O(1), excluding the input and result.
        Console.WriteLine(string.Join(" ", answer));
    }
}
