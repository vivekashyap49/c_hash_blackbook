using System;

// Input n followed by n words, separated by whitespace.
class Solution
{
    static void Main(string[] args)
    {
        string[] input = Console.In.ReadToEnd().Split(
            (char[])null, StringSplitOptions.RemoveEmptyEntries);

        int n = int.Parse(input[0]);

        if (n < 0)
        {
            Console.WriteLine("INVALID INPUT");
            return;
        }
        if (n == 0)
        {
            Console.WriteLine("");
            return;
        }

        string first = input[1];
        int length = 0;

        for (int i = 0; i < first.Length; i++)
        {
            bool match = true;

            for (int j = 2; j <= n; j++)
            {
                if (i >= input[j].Length || first[i] != input[j][i])
                {
                    match = false;
                    break;
                }
            }

            if (!match)
                break;

            length++;
        }

        Console.WriteLine(first.Substring(0, length));
    }
}

// Time: O(n * m), m is shortest word length plus one; O(1) extra space excluding input and output.
