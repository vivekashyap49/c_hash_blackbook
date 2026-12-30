using System;
using System.Collections.Generic;

// Print unique characters by descending frequency, breaking ties alphabetically.
class Solution
{
    static void Main(string[] args)
    {
        string s = Console.ReadLine() ?? "";
        Dictionary<char, int> freq = new Dictionary<char, int>();

        foreach (char ch in s)
        {
            if (freq.ContainsKey(ch))
                freq[ch]++;
            else
                freq[ch] = 1;
        }

        char[] arr = new char[freq.Count];
        freq.Keys.CopyTo(arr, 0);

        for (int i = 0; i < arr.Length; i++)
        {
            for (int j = i + 1; j < arr.Length; j++)
            {
                if (freq[arr[j]] > freq[arr[i]] ||
                    (freq[arr[j]] == freq[arr[i]] && arr[j] < arr[i]))
                {
                    char temp = arr[i];
                    arr[i] = arr[j];
                    arr[j] = temp;
                }
            }
        }

        Console.WriteLine("[" + string.Join(", ", arr) + "]");
    }
}

// Time: O(n + k^2); space: O(k), where k is the number of distinct characters.
