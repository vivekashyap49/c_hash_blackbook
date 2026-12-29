// Q05 - Fractional Knapsack (Additional Greedy Practice)
// You can take a complete item or a fraction of an item.
//
// Input:
// n capacity
// weight1 value1
// weight2 value2
// ...
//
// Output: Maximum total value, printed with two decimal places.
//
// Example:
// Input:
// 3 50
// 10 60
// 20 100
// 30 120
// Output:
// 240.00

using System;
using System.Globalization;

class Item
{
    public double Weight;
    public double Value;
    public double Ratio;
}

class Program
{
    static void Main()
    {
        string[] input = Console.In.ReadToEnd().Split(
            new char[] { ' ', '\n', '\r', '\t' },
            StringSplitOptions.RemoveEmptyEntries);

        int index = 0;
        int n;
        double capacity;

        if (input.Length < 2 ||
            !int.TryParse(input[index++], out n) ||
            !double.TryParse(input[index++], NumberStyles.Float,
                CultureInfo.InvariantCulture, out capacity) ||
            n < 0 || capacity < 0)
        {
            Console.WriteLine("INVALID INPUT");
            return;
        }

        if (input.Length - index < 2 * n)
        {
            Console.WriteLine("INVALID INPUT");
            return;
        }

        Item[] items = new Item[n];

        for (int i = 0; i < n; i++)
        {
            double weight, value;

            if (!double.TryParse(input[index++], NumberStyles.Float,
                    CultureInfo.InvariantCulture, out weight) ||
                !double.TryParse(input[index++], NumberStyles.Float,
                    CultureInfo.InvariantCulture, out value) ||
                weight <= 0 || value < 0)
            {
                Console.WriteLine("INVALID INPUT");
                return;
            }

            items[i] = new Item();
            items[i].Weight = weight;
            items[i].Value = value;
            items[i].Ratio = value / weight;
        }

        // Take items with the highest value per unit of weight first.
        Array.Sort(items, delegate(Item a, Item b)
        {
            return b.Ratio.CompareTo(a.Ratio);
        });

        double totalValue = 0.0;
        double remainingCapacity = capacity;

        for (int i = 0; i < n && remainingCapacity > 0; i++)
        {
            if (items[i].Weight <= remainingCapacity)
            {
                // The complete item fits.
                totalValue += items[i].Value;
                remainingCapacity -= items[i].Weight;
            }
            else
            {
                // Only a fraction of this item can fit.
                double fraction = remainingCapacity / items[i].Weight;
                totalValue += items[i].Value * fraction;
                remainingCapacity = 0;
            }
        }

        Console.WriteLine(totalValue.ToString("F2", CultureInfo.InvariantCulture));

        // Time Complexity: O(n log n) for sorting.
        // Extra Space: O(n) for storing the items.
    }
}
