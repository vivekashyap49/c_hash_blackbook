using System;

// Input: vehicles on line 1, wheels on line 2.
class Solution
{
    static void Main(string[] args)
    {
        if (!long.TryParse(Console.ReadLine(), out long v) ||
            !long.TryParse(Console.ReadLine(), out long w) ||
            v <= 0 || w < 2 || w % 2 != 0)
        {
            Console.WriteLine("INVALID INPUT");
            return;
        }

        // TW + FW = v and TW + 2*FW = w/2.
        long fw = w / 2 - v;
        long tw = v - fw;

        if (fw < 0 || fw > v)
        {
            Console.WriteLine("INVALID INPUT");
            return;
        }

        Console.WriteLine("TW =" + tw + " FW=" + fw);
    }
}

// Time and space: O(1).
