// Q06 - Monkeys Remaining on the Tree
// Input order from Q06 statement:
// n m p k j
// Values may be separated by spaces or new lines.
// n = total monkeys, m = bananas, p = peanuts,
// k = bananas eaten by one monkey, j = peanuts eaten by one monkey.
//
// A monkey can eat a full portion of bananas OR a full portion of peanuts.
// If there are leftovers in either supply, one final monkey can eat the
// remaining partial bananas and partial peanuts together.

using System;

class Solution
{
    static void Main(string[] args)
    {
        string[] tokens = Console.In.ReadToEnd().Split(
            (char[])null, StringSplitOptions.RemoveEmptyEntries);
        int index = 0;

        long monkeys, bananas, peanuts, bananasPerMonkey, peanutsPerMonkey;

        if (!long.TryParse((index < tokens.Length ? tokens[index++] : ""), out monkeys) ||
            !long.TryParse((index < tokens.Length ? tokens[index++] : ""), out bananas) ||
            !long.TryParse((index < tokens.Length ? tokens[index++] : ""), out peanuts) ||
            !long.TryParse((index < tokens.Length ? tokens[index++] : ""), out bananasPerMonkey) ||
            !long.TryParse((index < tokens.Length ? tokens[index++] : ""), out peanutsPerMonkey) ||
            monkeys < 0 || bananas < 0 || peanuts < 0 ||
            bananasPerMonkey <= 0 || peanutsPerMonkey <= 0)
        {
            Console.WriteLine("INVALID INPUT");
            return;
        }

        long monkeysEating = bananas / bananasPerMonkey +
                             peanuts / peanutsPerMonkey;

        // Both remaining supplies, if any, can be eaten by one final monkey.
        if (bananas % bananasPerMonkey != 0 ||
            peanuts % peanutsPerMonkey != 0)
        {
            monkeysEating++;
        }

        if (monkeysEating > monkeys)
            monkeysEating = monkeys;

        Console.WriteLine(monkeys - monkeysEating);

        // O(1) arithmetic and auxiliary space.
    }
}
