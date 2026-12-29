// Q53 - Reverse a String
// Input: One line containing the string.
// Output: The reversed string.
//
// C# strings cannot be changed character by character because strings are immutable.
// We convert the string to a char array, then reverse that array using two pointers.

using System;

class Program
{
    static void Main()
    {
        string input = Console.ReadLine();

        if (input == null)
            input = "";

        char[] characters = input.ToCharArray();

        int left = 0;
        int right = characters.Length - 1;

        while (left < right)
        {
            // Swap the characters at the two ends.
            char temporary = characters[left];
            characters[left] = characters[right];
            characters[right] = temporary;

            left++;
            right--;
        }

        string reversedString = new string(characters);
        Console.WriteLine(reversedString);

        // Time Complexity: O(n)
        // Extra Space: O(n) for converting the immutable string to char[].
        // The reversal itself uses O(1) extra space.
    }
}
