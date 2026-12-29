// Q35 - Rearrange Array Elements by Sign
// Input: n (even), followed by n values with equal positive and negative counts.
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
        if (n < 0 || n % 2 != 0) { Console.WriteLine("INVALID INPUT"); return; }

        int[] numbers = ReadArray(n);
        List<int> positive = new List<int>();
        List<int> negative = new List<int>();
        bool validInput = true;

        for (int i = 0; i < n; i++)
        {
            if (numbers[i] > 0)
                positive.Add(numbers[i]);
            else if (numbers[i] < 0)
                negative.Add(numbers[i]);
            else
                validInput = false; // The question specifies positive and negative values.
        }

        if (!validInput || positive.Count != negative.Count)
        {
            Console.WriteLine("INVALID INPUT");
            return;
        }

        int[] answer = new int[n];
        int position = 0;

        // Put one positive value and then one negative value.
        // The order within each group stays unchanged.
        for (int i = 0; i < positive.Count; i++)
        {
            answer[position] = positive[i];
            position++;
            answer[position] = negative[i];
            position++;
        }

        // Time: O(n). Extra space: O(n).
        PrintArray(answer);
    }
}
