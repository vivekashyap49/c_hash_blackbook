using System;

// Find LCM of two 32-bit integers (same or separate lines).
class Solution
{
    static void Main(string[] args)
    {
        string[] input = Console.In.ReadToEnd().Split(
            (char[])null, StringSplitOptions.RemoveEmptyEntries);
        long a = Math.Abs((long)int.Parse(input[0]));
        long b = Math.Abs((long)int.Parse(input[1]));

        if (a == 0 || b == 0)
        {
            Console.WriteLine(0);
            return;
        }

        long x = a;
        long y = b;

        while (y != 0)
        {
            long temp = x % y;
            x = y;
            y = temp;
        }

        // Divide before multiplying to avoid overflow.
        long lcm = (a / x) * b;
        Console.WriteLine(lcm);
    }
}

// Time: O(log(min(a, b))); space: O(1) apart from input.
