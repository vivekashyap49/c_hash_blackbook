// Q05 - Maximum Guests Present on a Cruise
// Input:
// T (number of hours)
// T integers: guests entering in each hour
// T integers: guests leaving in each hour
// Output: Maximum number of guests present at any time.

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
        int hours;
        if (!int.TryParse(ReadToken(), out hours) || hours < 0)
        {
            Console.WriteLine("INVALID INPUT");
            return;
        }

        long[] entering = new long[hours];
        long[] leaving = new long[hours];

        for (int i = 0; i < hours; i++)
        {
            if (!long.TryParse(ReadToken(), out entering[i]) || entering[i] < 0)
            {
                Console.WriteLine("INVALID INPUT");
                return;
            }
        }

        for (int i = 0; i < hours; i++)
        {
            if (!long.TryParse(ReadToken(), out leaving[i]) || leaving[i] < 0)
            {
                Console.WriteLine("INVALID INPUT");
                return;
            }
        }

        long presentGuests = 0;
        long maximumGuests = 0;

        for (int i = 0; i < hours; i++)
        {
            presentGuests = presentGuests + entering[i] - leaving[i];

            if (presentGuests < 0)
            {
                Console.WriteLine("INVALID INPUT");
                return;
            }

            if (presentGuests > maximumGuests)
                maximumGuests = presentGuests;
        }

        Console.WriteLine(maximumGuests);

        // Time Complexity: O(T)
        // Extra Space: O(T) for the two input arrays.
    }
}
