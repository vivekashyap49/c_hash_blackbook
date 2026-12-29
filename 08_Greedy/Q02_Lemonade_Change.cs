// Q02 - Lemonade Change
// Blackbook question.
//
// Each lemonade costs $5.
// Customers pay in order using only $5, $10, or $20 bills.
// Return true if correct change can be given to every customer.
//
// Input:
// n
// b1 b2 ... bn
//
// Output: true or false
//
// Example:
// Input:
// 5
// 5 5 5 10 20
// Output:
// true

using System;

class Program
{
    static void Main()
    {
        string[] input = Console.In.ReadToEnd().Split(
            new char[] { ' ', '\n', '\r', '\t' },
            StringSplitOptions.RemoveEmptyEntries);

        int index = 0;
        int n;

        if (input.Length == 0 ||
            !int.TryParse(input[index++], out n) ||
            n < 0)
        {
            Console.WriteLine("INVALID INPUT");
            return;
        }

        if (input.Length - index < n)
        {
            Console.WriteLine("INVALID INPUT");
            return;
        }

        int fiveDollarBills = 0;
        int tenDollarBills = 0;
        bool canGiveChange = true;

        for (int i = 0; i < n; i++)
        {
            int bill;

            if (!int.TryParse(input[index++], out bill))
            {
                Console.WriteLine("INVALID INPUT");
                return;
            }

            if (bill == 5)
            {
                // No change is needed.
                fiveDollarBills++;
            }
            else if (bill == 10)
            {
                // Give one $5 bill as change.
                if (fiveDollarBills > 0)
                {
                    fiveDollarBills--;
                    tenDollarBills++;
                }
                else
                {
                    canGiveChange = false;
                    break;
                }
            }
            else if (bill == 20)
            {
                // Prefer one $10 and one $5 bill.
                // Keep smaller bills when possible for future customers.
                if (tenDollarBills > 0 && fiveDollarBills > 0)
                {
                    tenDollarBills--;
                    fiveDollarBills--;
                }
                else if (fiveDollarBills >= 3)
                {
                    fiveDollarBills -= 3;
                }
                else
                {
                    canGiveChange = false;
                    break;
                }
            }
            else
            {
                Console.WriteLine("INVALID INPUT");
                return;
            }
        }

        Console.WriteLine(canGiveChange ? "true" : "false");

        // Time Complexity: O(n), one pass through the customers.
        // Extra Space: O(1), only two counters are maintained.
    }
}
