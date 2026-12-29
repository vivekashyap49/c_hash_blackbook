// Q10 - Sort Items by Risk Level (0, 1 and 2)
// Input: n, followed by n integers. Every value must be 0, 1 or 2.
// Output: The array sorted in ascending order.
//
// Dutch National Flag algorithm uses three pointers.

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
        int n;
        if (!int.TryParse(ReadToken(), out n) || n < 0)
        {
            Console.WriteLine("INVALID INPUT");
            return;
        }

        int[] arr = new int[n];

        for (int i = 0; i < n; i++)
        {
            if (!int.TryParse(ReadToken(), out arr[i]) ||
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
                Swap(arr, low, middle);
                low++;
                middle++;
            }
            else if (arr[middle] == 1)
            {
                middle++;
            }
            else
            {
                Swap(arr, middle, high);
                high--;
            }
        }

        Console.WriteLine(string.Join(" ", arr));

        // Time Complexity: O(n)
        // Extra Space: O(1)
    }

    static void Swap(int[] arr, int first, int second)
    {
        int temporary = arr[first];
        arr[first] = arr[second];
        arr[second] = temporary;
    }
}
