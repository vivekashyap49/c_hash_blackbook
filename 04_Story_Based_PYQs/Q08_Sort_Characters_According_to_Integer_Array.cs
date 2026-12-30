using System;

// Input: n, n integer keys, then n single-character tokens.
class Solution
{
    static void Main(string[] args)
    {
        string[] input = Console.In.ReadToEnd().Split(
            (char[])null, StringSplitOptions.RemoveEmptyEntries);
        int n = int.Parse(input[0]);
        if (n < 0)
        {
            Console.Write("INVALID INPUT");
            return;
        }

        int[] a = new int[n];
        char[] b = new char[n];

        for (int i = 0; i < n; i++)
            a[i] = int.Parse(input[i + 1]);

        for (int i = 0; i < n; i++)
        {
            string token = input[n + i + 1];
            if (token.Length != 1)
            {
                Console.Write("INVALID INPUT");
                return;
            }
            b[i] = token[0];
        }

        // Stable insertion sort: move each key and character together.
        for (int i = 1; i < n; i++)
        {
            int key = a[i];
            char ch = b[i];
            int j = i - 1;

            while (j >= 0 && a[j] > key)
            {
                a[j + 1] = a[j];
                b[j + 1] = b[j];
                j--;
            }

            a[j + 1] = key;
            b[j + 1] = ch;
        }

        foreach (char ch in b)
            Console.Write(ch + " ");
    }
}

// Time: O(n^2); extra algorithm space: O(1), excluding input arrays.
