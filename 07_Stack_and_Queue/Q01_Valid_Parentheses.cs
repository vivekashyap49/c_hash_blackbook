// Q01 - Valid Parentheses
// Input: One line containing brackets: (), {}, and [].
// Output: true if every bracket is correctly matched; otherwise false.
// An empty string is considered valid.

using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        string input = Console.ReadLine() ?? "";
        Stack<char> stack = new Stack<char>();
        bool isValid = true;

        foreach (char ch in input)
        {
            if (ch == '(' || ch == '{' || ch == '[')
            {
                stack.Push(ch);
            }
            else if (ch == ')' || ch == '}' || ch == ']')
            {
                if (stack.Count == 0)
                {
                    isValid = false;
                    break;
                }

                char opening = stack.Pop();

                if ((ch == ')' && opening != '(') ||
                    (ch == '}' && opening != '{') ||
                    (ch == ']' && opening != '['))
                {
                    isValid = false;
                    break;
                }
            }
            else
            {
                // The standard problem contains only bracket characters.
                isValid = false;
                break;
            }
        }

        if (stack.Count != 0)
            isValid = false;

        Console.WriteLine(isValid ? "true" : "false");

        // Time Complexity: O(n)
        // Extra Space: O(n) in the worst case for the stack.
    }
}
