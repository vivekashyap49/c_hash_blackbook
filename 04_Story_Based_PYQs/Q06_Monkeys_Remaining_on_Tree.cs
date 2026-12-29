// Q06 - Monkeys Remaining on the Tree
// Input order from Q06 statement:
// n m p k j
// n = total monkeys, m = bananas, p = peanuts,
// k = bananas eaten by one monkey, j = peanuts eaten by one monkey.
//
// A monkey can eat a full portion of bananas OR a full portion of peanuts.
// If there are leftovers in either supply, one final monkey can eat the
// remaining partial bananas and partial peanuts together.

using System;

class Program
{
    static void Main()
    {
        string[] input = (Console.ReadLine() ?? "").Split(
            new char[] { ' ', '\t' },
            StringSplitOptions.RemoveEmptyEntries);

        if (input.Length != 5)
        {
            Console.WriteLine("INVALID INPUT");
            return;
        }

        long monkeys, bananas, peanuts, bananasPerMonkey, peanutsPerMonkey;

        if (!long.TryParse(input[0], out monkeys) ||
            !long.TryParse(input[1], out bananas) ||
            !long.TryParse(input[2], out peanuts) ||
            !long.TryParse(input[3], out bananasPerMonkey) ||
            !long.TryParse(input[4], out peanutsPerMonkey) ||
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

        // Time Complexity: O(1)
        // Extra Space: O(1)
    }
}
