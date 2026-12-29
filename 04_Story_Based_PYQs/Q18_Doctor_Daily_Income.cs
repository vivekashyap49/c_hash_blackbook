// Q18 - Doctor's Daily Income
// Input: Patient ages, one per line. Press Enter on an empty line to stop.
// Maximum 20 patients are allowed.
// Fees: age < 17 => 200 INR; age 17-40 => 400 INR; age > 40 => 300 INR.
// Valid age range: 1 to 120.
// Output: Total Income <amount> INR

using System;

class Program
{
    static void Main()
    {
        long totalIncome = 0;
        int patientCount = 0;

        while (true)
        {
            string line = Console.ReadLine();

            // An empty line means no more patients.
            if (line == null || line.Trim().Length == 0)
                break;

            string[] ageTokens = line.Split(
                new char[] { ' ', '\t' },
                StringSplitOptions.RemoveEmptyEntries);

            for (int i = 0; i < ageTokens.Length; i++)
            {
                int age;

                if (!int.TryParse(ageTokens[i], out age) ||
                    age < 1 || age > 120)
                {
                    Console.WriteLine("INVALID INPUT");
                    return;
                }

                patientCount++;

                if (patientCount > 20)
                {
                    Console.WriteLine("INVALID INPUT");
                    return;
                }

                if (age < 17)
                    totalIncome += 200;
                else if (age <= 40)
                    totalIncome += 400;
                else
                    totalIncome += 300;
            }
        }

        Console.WriteLine("Total Income " + totalIncome + " INR");

        // Time Complexity: O(p), where p is the number of patients.
        // Extra Space: O(1), excluding the current input line.
    }
}
