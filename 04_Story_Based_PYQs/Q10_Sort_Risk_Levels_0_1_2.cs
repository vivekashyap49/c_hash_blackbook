// Q10 - Sort Items by Risk Level (0, 1 and 2)
// Input: n, followed by n integers. Every value must be 0, 1 or 2.
// Output: The array sorted in ascending order.
//
// Dutch National Flag algorithm uses three pointers.

using System;

class Solution
{
    static void Main(string[] args)
    {
        string[] tokens = Console.In.ReadToEnd().Split(
            (char[])null, StringSplitOptions.RemoveEmptyEntries);
        int index = 0;

        if (!int.TryParse((index < tokens.Length ? tokens[index++] : ""), out int n) || n < 0)
        {
            Console.WriteLine("INVALID INPUT");
            return;
        }

        int[] arr = new int[n];

        for (int i = 0; i < n; i++)
        {
            if (!int.TryParse((index < tokens.Length ? tokens[index++] : ""), out arr[i]) ||
                arr[i] < 0 || arr[i] > 2)
            {
                Console.WriteLine("INVALID INPUT");
                return;
            }
        }

        int low = 0;
        int middle = 0;
        int high = n - 1;

        while (middle <= high)
        {
            if (arr[middle] == 0)
            {
                int temp = arr[low];
                arr[low] = arr[middle];
                arr[middle] = temp;
                low++;
                middle++;
            }
            else if (arr[middle] == 1)
            {
                middle++;
            }
            else
            {
                int temp = arr[middle];
                arr[middle] = arr[high];
                arr[high] = temp;
                high--;
            }
        }

        Console.WriteLine(string.Join(" ", arr));

        // Time Complexity: O(n)
        // Extra Space: O(1)
    }

}
