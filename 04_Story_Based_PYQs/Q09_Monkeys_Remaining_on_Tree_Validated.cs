// Q09 - Monkeys Remaining on the Tree (Validated Version)
// IMPORTANT: Q09 explicitly specifies this input order:
// n k j m p
// n = total monkeys, k = bananas per monkey, j = peanuts per monkey,
// m = total bananas, p = total peanuts.
//
// If there are leftovers in either supply, one final monkey can eat
// the remaining partial bananas and partial peanuts together.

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

        long monkeys, bananasPerMonkey, peanutsPerMonkey, bananas, peanuts;

        if (!long.TryParse(input[0], out monkeys) ||
            !long.TryParse(input[1], out bananasPerMonkey) ||
            !long.TryParse(input[2], out peanutsPerMonkey) ||
            !long.TryParse(input[3], out bananas) ||
            !long.TryParse(input[4], out peanuts) ||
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

        // Time Complexity: O(1)
        // Extra Space: O(1)
    }
}
