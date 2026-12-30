using System;
using System.Collections.Generic;

// Input: bracket string. Output true or false.
class Solution
{
    static void Main(string[] args)
    {
        string s = Console.ReadLine() ?? "";
        Stack<char> stack = new Stack<char>();

        foreach (char ch in s)
        {
            if (ch == '(' || ch == '[' || ch == '{')
                stack.Push(ch);
            else
            {
                if (stack.Count == 0)
                {
                    Console.WriteLine("false");
                    return;
                }

                char open = stack.Pop();

                if (!((open == '(' && ch == ')') ||
                      (open == '[' && ch == ']') ||
                      (open == '{' && ch == '}')))
                {
                    Console.WriteLine("false");
                    return;
                }
            }
        }

        Console.WriteLine(stack.Count == 0 ? "true" : "false");
    }
}

// Time: O(n); space: O(n).
