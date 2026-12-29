// Q01 - Assign Cookies
// Blackbook question.
//
// Input:
// n m
// g1 g2 ... gn
// s1 s2 ... sm
//
// n = number of children
// m = number of cookies
// gi = minimum cookie size required by child i
// si = size of cookie i
//
// Output: Maximum number of children who can receive a suitable cookie.
//
// Example:
// Input:
// 3 2
// 1 2 3
// 1 1
// Output:
// 1

using System;

class Program
{
    static void Main()
    {
        string[] input = Console.In.ReadToEnd().Split(
            new char[] { ' ', '\n', '\r', '\t' },
            StringSplitOptions.RemoveEmptyEntries);

        int index = 0;
        int n, m;

        if (input.Length < 2 ||
            !int.TryParse(input[index++], out n) ||
            !int.TryParse(input[index++], out m) ||
            n < 0 || m < 0)
        {
            Console.WriteLine("INVALID INPUT");
            return;
        }

        if (input.Length - index < n + m)
        {
            Console.WriteLine("INVALID INPUT");
            return;
        }

        int[] greed = new int[n];
        int[] cookies = new int[m];

        for (int i = 0; i < n; i++)
        {
            if (!int.TryParse(input[index++], out greed[i]) || greed[i] < 0)
            {
                Console.WriteLine("INVALID INPUT");
                return;
            }
        }

        for (int i = 0; i < m; i++)
        {
            if (!int.TryParse(input[index++], out cookies[i]) || cookies[i] < 0)
            {
                Console.WriteLine("INVALID INPUT");
                return;
            }
        }

        // Give smaller cookies to children with smaller greed factors first.
        Array.Sort(greed);
        Array.Sort(cookies);

        int child = 0;
        int cookie = 0;
        int satisfiedChildren = 0;

        while (child < n && cookie < m)
        {
            if (cookies[cookie] >= greed[child])
            {
                // This cookie is sufficient for this child.
                satisfiedChildren++;
                child++;
                cookie++;
            }
            else
            {
                // This cookie is too small, so try the next cookie.
                cookie++;
            }
        }

        Console.WriteLine(satisfiedChildren);

        // Time Complexity: O(n log n + m log m) for sorting.
        // Extra Space: O(n + m) for the two input arrays.
    }
}
