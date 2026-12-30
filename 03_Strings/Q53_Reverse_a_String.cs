using System;

// Reverse the input string.
class Solution
{
    static void Main(string[] args)
    {
        string s = Console.ReadLine() ?? "";
        char[] arr = s.ToCharArray();

        int left = 0;
        int right = arr.Length - 1;

        while (left < right)
        {
            char temp = arr[left];
            arr[left] = arr[right];
            arr[right] = temp;
            left++;
            right--;
        }

        Console.WriteLine(new string(arr));
    }
}

// Time: O(n); space: O(n) for the character array.
