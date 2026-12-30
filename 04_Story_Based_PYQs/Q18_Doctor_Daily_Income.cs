using System;

// Input: patient ages until an empty line or EOF; maximum 20.
class Solution
{
    static void Main(string[] args)
    {
        int total = 0;
        int count = 0;

        while (true)
        {
            string line = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(line))
                break;

            string[] ages = line.Split((char[])null, StringSplitOptions.RemoveEmptyEntries);

            foreach (string token in ages)
            {
                count++;
                if (!int.TryParse(token, out int age) ||
                    age < 1 || age > 120 || count > 20)
                {
                    Console.WriteLine("INVALID INPUT");
                    return;
                }

                if (age < 17)
                    total += 200;
                else if (age <= 40)
                    total += 400;
                else
                    total += 300;
            }
        }

        Console.WriteLine("Total Income " + total + " INR");
    }
}

// Time: O(p) for p ages; space: O(1) excluding the input line.
