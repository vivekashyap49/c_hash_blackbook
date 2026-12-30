// Q09 - Monkeys Remaining on the Tree (Validated Version)
// IMPORTANT: Q09 explicitly specifies this input order:
// n k j m p
// Values may be separated by spaces or new lines.
// n = total monkeys, k = bananas per monkey, j = peanuts per monkey,
// m = total bananas, p = total peanuts.
//
// If there are leftovers in either supply, one final monkey can eat
// the remaining partial bananas and partial peanuts together.

using System;

class Solution
{
    static void Main(string[] args)
    {
        string[] tokens = Console.In.ReadToEnd().Split(
            (char[])null, StringSplitOptions.RemoveEmptyEntries);
        int index = 0;

        long monkeys, bananasPerMonkey, peanutsPerMonkey, bananas, peanuts;

        if (!long.TryParse((index < tokens.Length ? tokens[index++] : ""), out monkeys) ||
            !long.TryParse((index < tokens.Length ? tokens[index++] : ""), out bananasPerMonkey) ||
            !long.TryParse((index < tokens.Length ? tokens[index++] : ""), out peanutsPerMonkey) ||
            !long.TryParse((index < tokens.Length ? tokens[index++] : ""), out bananas) ||
            !long.TryParse((index < tokens.Length ? tokens[index++] : ""), out peanuts) ||
            monkeys <= 0 || bananasPerMonkey <= 0 || peanutsPerMonkey <= 0 ||
            bananas < 0 || peanuts < 0)
        {
            Console.WriteLine("INVALID INPUT");
            return;
        }

        long monkeysEating = bananas / bananasPerMonkey +
                             peanuts / peanutsPerMonkey;

        if (bananas % bananasPerMonkey != 0 ||
            peanuts % peanutsPerMonkey != 0)
        {
            monkeysEating++;
        }

        if (monkeysEating > monkeys)
            monkeysEating = monkeys;

        long monkeysRemaining = monkeys - monkeysEating;

        Console.WriteLine("Number of Monkeys left on the Tree:" + monkeysRemaining);

        // O(1) arithmetic and auxiliary space.
    }
}
