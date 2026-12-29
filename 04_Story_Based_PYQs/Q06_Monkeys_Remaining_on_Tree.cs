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

class Program
{
    static string[] tokens = new string[0];
    static int tokenIndex = 0;

    static string ReadToken()
    {
        while (tokenIndex >= tokens.Length)
        {
            string line = Console.ReadLine();
            if (line == null)
                return "";

            tokens = line.Split(new char[] { ' ', '\t' },
                StringSplitOptions.RemoveEmptyEntries);
            tokenIndex = 0;
        }

        return tokens[tokenIndex++];
    }

    static void Main()
    {
        long monkeys, bananas, peanuts, bananasPerMonkey, peanutsPerMonkey;

        if (!long.TryParse(ReadToken(), out monkeys) ||
            !long.TryParse(ReadToken(), out bananas) ||
            !long.TryParse(ReadToken(), out peanuts) ||
            !long.TryParse(ReadToken(), out bananasPerMonkey) ||
            !long.TryParse(ReadToken(), out peanutsPerMonkey) ||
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
        // Extra Space: O(1), excluding the small input-token buffer.
    }
}
