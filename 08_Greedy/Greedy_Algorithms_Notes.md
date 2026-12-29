# Greedy Algorithms — C# Study Notes

## 1. What is a Greedy Algorithm?

A greedy algorithm builds an answer step by step. At each step, it chooses the option that looks best at that moment.

The key idea is to make a locally optimal choice with the aim of reaching a globally optimal answer.

Greedy is not correct for every problem. A locally best choice may prevent the best overall answer. Always check whether the problem has a valid greedy-choice property.

## 2. Greedy strategy checklist

Before writing a greedy solution, ask:

1. What decision must be made at each step?
2. What is the locally best choice?
3. Why is it safe to make that choice now?
4. Can the remaining problem still be solved optimally?
5. Can sorting or a single traversal make the solution efficient?

A proof often uses an exchange argument: show that an optimal solution can be changed to include the greedy choice without making the result worse.

## 3. Assign Cookies — IMPORTANT (Blackbook)

### Problem

There are n children and m cookies.

- Each child has a greed factor.
- Each cookie has a size.
- A child is satisfied when the assigned cookie size is greater than or equal to the child's greed factor.
- Each child and each cookie can be assigned at most once.

Return the maximum number of satisfied children.

### Greedy approach

1. Sort greed factors in ascending order.
2. Sort cookie sizes in ascending order.
3. Start with the least greedy child and the smallest cookie.
4. If the cookie is large enough, assign it and move to the next child and cookie.
5. Otherwise, discard that cookie and try the next larger cookie.

### Example

```text
Greed:  1 2 3
Cookie: 1 1

Answer: 1
```

The two smallest cookies cannot satisfy children with greed factors 2 or 3.

### C# sorting syntax

```csharp
Array.Sort(greed);
Array.Sort(cookies);
```

### Complexity

- Time: O(n log n + m log m)
- Extra space: O(n + m) for the arrays.

## 4. Lemonade Change — IMPORTANT (Blackbook)

### Problem

Each lemonade costs $5. Customers pay in order using $5, $10, or $20 bills.

Return true if correct change can be given to every customer.

### Greedy approach

Maintain two counters:
- `fiveDollarBills`
- `tenDollarBills`

Cases:

| Customer pays | Change required | Action |
|---|---|---|
| $5 | $0 | Keep the $5 bill |
| $10 | $5 | Give one $5 bill |
| $20 | $15 | Prefer one $10 + one $5; otherwise give three $5 bills |

Why prefer $10 + $5 for a $20 customer? A $5 bill is more useful for a future $10 customer, so preserve smaller bills when possible.

### Complexity

- Time: O(n)
- Extra space: O(1)

## 5. Jump Game I — IMPORTANT (Blackbook)

### Problem

Each array element tells the maximum number of positions you can move forward from that index.

Return true if the last index is reachable from index 0.

### Greedy approach

Maintain `maxReach`, the farthest index reachable so far.

For every index i:
1. If `i > maxReach`, the current index cannot be reached. Return false.
2. Update `maxReach = max(maxReach, i + jumps[i])`.
3. If `maxReach >= n - 1`, the last index is reachable.

### Example 1

```text
Array:  2 3 1 1 4
Answer: true
```

### Example 2

```text
Array:  3 2 1 0 4
Answer: false
```

The zero at index 3 prevents progress to index 4.

### Complexity

- Time: O(n)
- Auxiliary space: O(1), excluding the input array.

## 6. Activity Selection — Additional Interview Practice

### Problem

Select the maximum number of activities that do not overlap.

Each activity has a start and finish time.

### Greedy approach

1. Sort all activities by finish time.
2. Select the activity that finishes earliest.
3. Select the next activity only if its start time is greater than or equal to the finish time of the last selected activity.
4. Continue until all activities are checked.

Why sort by finish time? Finishing early leaves as much time as possible for later activities.

### Complexity

- Time: O(n log n)
- Extra space: O(n) to store activities.

## 7. Fractional Knapsack — Additional Interview Practice

### Problem

A bag has a fixed capacity. Each item has a weight and a value. You may take a fraction of an item.

Maximize the total value without exceeding the capacity.

### Greedy approach

Calculate:

```text
valuePerWeight = value / weight
```

1. Sort items by value per unit weight in descending order.
2. Take a complete item if it fits.
3. Otherwise, take the fraction that fits in the remaining capacity.
4. Stop when the bag is full.

### Important distinction

- Fractional Knapsack: fractions are allowed; greedy by value/weight is optimal.
- 0/1 Knapsack: an item must be taken completely or not at all; this simple greedy strategy is not always optimal.

### Complexity

- Time: O(n log n)
- Extra space: O(n)

## 8. Job Sequencing with Deadlines — Additional Interview Practice

### Problem

Each job:
- Takes one unit of time.
- Has a deadline.
- Gives a profit if completed by its deadline.

Choose jobs to maximize profit.

### Greedy approach

1. Sort jobs by profit in descending order.
2. For each job, try to place it in the latest free time slot at or before its deadline.
3. If no such slot exists, skip the job.
4. Add the profit of every scheduled job.

Why use the latest free slot? It leaves earlier slots available for jobs with tighter deadlines.

### Complexity

The implementation in this folder uses a simple slot scan:

- Time: O(n log n + n × min(maxDeadline, n))
- Extra space: O(n)

A Disjoint Set Union (DSU) implementation can make slot searches faster, but the simple array version is easier to understand initially.

## 9. C# concepts used

### Sorting an integer array

```csharp
Array.Sort(numbers);
```

### Sorting objects using a comparison

```csharp
Array.Sort(items, delegate(Item a, Item b)
{
    return a.Value.CompareTo(b.Value);
});
```

For descending order:

```csharp
return b.Value.CompareTo(a.Value);
```

### Maximum value

```csharp
maxReach = Math.Max(maxReach, currentReach);
```

### Long for larger sums

```csharp
long totalProfit = 0;
totalProfit += profit;
```

Use `long` when the sum may exceed the range of `int`.

## 10. Common mistakes

- Assuming every problem can be solved greedily.
- Sorting in the wrong direction.
- In Assign Cookies, using one cookie for more than one child.
- In Lemonade Change, forgetting to track available change.
- In Lemonade Change, always giving three $5 bills for a $20 bill when a $10 + $5 combination is available.
- In Jump Game, confusing the current jump length with the farthest reachable index.
- In Activity Selection, sorting by start time instead of finish time.
- Applying Fractional Knapsack logic to 0/1 Knapsack.
- In Job Sequencing, placing a job in the earliest free slot instead of the latest available slot.

## 11. Complexity revision

| Problem | Time | Auxiliary Space |
|---|---:|---:|
| Assign Cookies | O(n log n + m log m) | O(1) beyond input arrays |
| Lemonade Change | O(n) | O(1) |
| Jump Game I | O(n) | O(1) |
| Activity Selection | O(n log n) | O(n) |
| Fractional Knapsack | O(n log n) | O(n) |
| Job Sequencing | O(n log n + n × min(maxDeadline, n)) | O(n) |
