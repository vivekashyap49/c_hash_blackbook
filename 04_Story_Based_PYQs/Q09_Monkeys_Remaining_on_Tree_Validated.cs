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
        long monkeys, bananasPerMonkey, peanutsPerMonkey, bananas, peanuts;

        if (!long.TryParse(ReadToken(), out monkeys) ||
            !long.TryParse(ReadToken(), out bananasPerMonkey) ||
            !long.TryParse(ReadToken(), out peanutsPerMonkey) ||
            !long.TryParse(ReadToken(), out bananas) ||
            !long.TryParse(ReadToken(), out peanuts) ||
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
        // Extra Space: O(1), excluding the small input-token buffer.
    }
}
