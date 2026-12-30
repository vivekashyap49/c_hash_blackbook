using System;
using System.Globalization;

// Input: n capacity, then n weight/value pairs. Fractions are allowed.
class Item
{
    public double Weight;
    public double Value;
    public double Ratio;
}

class Solution
{
    static void Main(string[] args)
    {
        string[] input = Console.In.ReadToEnd().Split(
            (char[])null, StringSplitOptions.RemoveEmptyEntries);

        if (input.Length < 2 || !int.TryParse(input[0], out int n) ||
            !double.TryParse(input[1], NumberStyles.Float,
                CultureInfo.InvariantCulture, out double capacity) ||
            n < 0 || capacity < 0 || !double.IsFinite(capacity) ||
            input.Length - 2 < 2L * n)
        {
            Console.WriteLine("INVALID INPUT");
            return;
        }

        Item[] arr = new Item[n];
        int index = 2;

        for (int i = 0; i < n; i++)
        {
            if (!double.TryParse(input[index++], NumberStyles.Float,
                    CultureInfo.InvariantCulture, out double weight) ||
                !double.TryParse(input[index++], NumberStyles.Float,
                    CultureInfo.InvariantCulture, out double value) ||
                weight <= 0 || value < 0 ||
                !double.IsFinite(weight) || !double.IsFinite(value))
            {
                Console.WriteLine("INVALID INPUT");
                return;
            }

            arr[i] = new Item();
            arr[i].Weight = weight;
            arr[i].Value = value;
            arr[i].Ratio = value / weight;
        }

        // Highest value per unit weight first.
        Array.Sort(arr, (a, b) => b.Ratio.CompareTo(a.Ratio));

        double total = 0;

        foreach (Item item in arr)
        {
            if (capacity <= 0)
                break;

            double take = Math.Min(capacity, item.Weight);
            total += item.Value * (take / item.Weight);
            capacity -= take;
        }

        Console.WriteLine(total.ToString("F2", CultureInfo.InvariantCulture));
    }
}

// Time: O(n log n); space: O(n).
