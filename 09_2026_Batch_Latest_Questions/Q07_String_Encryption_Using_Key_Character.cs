using System;

// Input: n, key list, selected key character and plaintext (four lines).
class Solution
{
    static void Main(string[] args)
    {
        if (!int.TryParse(Console.ReadLine(), out int n) || n <= 0)
        {
            Console.WriteLine("INVALID INPUT");
            return;
        }

        string keys = Console.ReadLine();
        string selected = Console.ReadLine();
        string text = Console.ReadLine();

        if (keys == null || selected == null || text == null)
        {
            Console.WriteLine("INVALID INPUT");
            return;
        }

        keys = keys.Replace("[", "").Replace("]", "").Replace(",", " ");
        string[] parts = keys.Split((char[])null, StringSplitOptions.RemoveEmptyEntries);

        string available;

        if (parts.Length == 1 && parts[0].Length == n)
            available = parts[0];
        else if (parts.Length == n)
        {
            foreach (string part in parts)
            {
                if (part.Length != 1)
                {
                    Console.WriteLine("INVALID INPUT");
                    return;
                }
            }

            available = string.Concat(parts);
        }
        else
        {
            Console.WriteLine("INVALID INPUT");
            return;
        }

        available = available.ToUpperInvariant();
        selected = selected.Trim().ToUpperInvariant();
        text = text.Trim().ToUpperInvariant();

        if (selected.Length != 1 || selected[0] < 'A' || selected[0] > 'Z' ||
            !available.Contains(selected) || text.Length == 0)
        {
            Console.WriteLine("INVALID INPUT");
            return;
        }

        int key = selected[0] - 'A' + 1;
        int[] answer = new int[text.Length];

        for (int i = 0; i < text.Length; i++)
        {
            if (text[i] < 'A' || text[i] > 'Z')
            {
                Console.WriteLine("INVALID INPUT");
                return;
            }

            answer[i] = text[i] - 'A' + 1 + key;
        }

        Console.WriteLine("Key: " + key);
        Console.WriteLine("Encrypted: " + string.Join(" ", answer));
    }
}

// Time: O(n+m) for key list and plaintext; space: O(n+m).
