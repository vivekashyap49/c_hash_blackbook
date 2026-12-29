// Q04 - Trapping Rainwater
// Input: n, followed by n non-negative bar heights.
// Output: Total units of water trapped between the bars.
//
// Two pointers are used to avoid building separate leftMax and rightMax arrays.

using System;

class Program
{
    static void Main()
    {
        string[] tokens = Console.In.ReadToEnd().Split(
            new char[] { ' ', '\n', '\r', '\t' },
            StringSplitOptions.RemoveEmptyEntries);

        int index = 0;
        int n;

        if (tokens.Length == 0 || !int.TryParse(tokens[index++], out n) || n < 0)
        {
            Console.WriteLine("INVALID INPUT");
            return;
        }

        if (tokens.Length - index < n)
        {
            Console.WriteLine("INVALID INPUT");
            return;
        }

        int[] height = new int[n];

        for (int i = 0; i < n; i++)
        {
            if (!int.TryParse(tokens[index++], out height[i]) || height[i] < 0)
            {
                Console.WriteLine("INVALID INPUT");
                return;
            }
        }

        int left = 0;
        int right = n - 1;
        int leftMax = 0;
        int rightMax = 0;
        long trappedWater = 0;

        while (left < right)
        {
            if (height[left] <= height[right])
            {
                if (height[left] >= leftMax)
                    leftMax = height[left];
                else
                    trappedWater += leftMax - height[left];

                left++;
            }
            else
            {
                if (height[right] >= rightMax)
                    rightMax = height[right];
                else
                    trappedWater += rightMax - height[right];

                right--;
            }
        }

        Console.WriteLine(trappedWater);

        // Time Complexity: O(n)
        // Extra Space: O(1), excluding the input array.
    }
}
