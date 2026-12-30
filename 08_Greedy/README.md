# 08 — Greedy Algorithms

Source: `DSA BLACKBOOK.pdf`, page 57.

The Blackbook lists three Greedy problems. All three are implemented below as standalone C# console programs. Three additional standard greedy interview problems are included for practice.

## Coding style

- Every `.cs` file uses `class Solution` and `static void Main(string[] args)`.
- Input is read from standard input; sample values are not hardcoded.
- No decorative prompts are printed, so the solutions are suitable for online judges and TCS NQT-style practice.
- Comments explain the greedy choice and time/space complexity.
- Inputs are validated where practical.
- Run or compile only one question file at a time.

## A. Questions from the Blackbook

| File | Problem | Time Complexity |
|---|---|---:|
| Q01 | Assign Cookies | O(n log n + m log m) |
| Q02 | Lemonade Change | O(n) |
| Q03 | Jump Game I | O(n) |

## B. Additional Greedy Interview Practice

| File | Problem | Time Complexity |
|---|---|---:|
| Q04 | Activity Selection | O(n log n) |
| Q05 | Fractional Knapsack | O(n log n) |
| Q06 | Job Sequencing with Deadlines | O(n log n + n × min(maxDeadline, n)) |

## Input formats

Enter raw values separated by spaces or new lines. Do not enter labels or commas.

| Question | Input format |
|---|---|
| Q01 — Assign Cookies | First line: `n m`. Next n integers: children's greed factors. Next m integers: cookie sizes. |
| Q02 — Lemonade Change | First line: `n`. Next n integers: bills in customer order (5, 10, or 20). |
| Q03 — Jump Game I | First line: `n`. Next n non-negative integers: maximum jump lengths. |
| Q04 — Activity Selection | First line: `n`. Then n pairs: `start finish`. |
| Q05 — Fractional Knapsack | First line: `n capacity`. Then n pairs: `weight value`. Weights must be positive. |
| Q06 — Job Sequencing | First line: `n`. Then n pairs: `deadline profit`. Each job takes one time unit. |

## Sample test cases

### Q01 — Assign Cookies

Input:
```text
3 2
1 2 3
1 1
```
Output:
```text
1
```

Explanation: Only the child with greed factor 1 can receive one of the available cookies.

### Q02 — Lemonade Change

Input:
```text
5
5 5 5 10 20
```
Output:
```text
true
```

Explanation: The $20 customer receives one $10 bill and one $5 bill as change.

### Q03 — Jump Game I

Input:
```text
5
2 3 1 1 4
```
Output:
```text
true
```

Another test:

Input:
```text
5
3 2 1 0 4
```
Output:
```text
false
```

### Q04 — Activity Selection

Input:
```text
4
1 2
3 4
0 6
5 7
```
Output:
```text
3
```

### Q05 — Fractional Knapsack

Input:
```text
3 50
10 60
20 100
30 120
```
Output:
```text
240.00
```

### Q06 — Job Sequencing with Deadlines

Input:
```text
4
4 20
1 10
1 40
1 30
```
Output:
```text
2 60
```

## Greedy decisions used

1. **Assign Cookies:** Sort children and cookies. Satisfy the least greedy child with the smallest cookie that is large enough.
2. **Lemonade Change:** Track the number of $5 and $10 bills. For a $20 bill, prefer giving one $10 plus one $5 instead of three $5 bills.
3. **Jump Game I:** Track the farthest index reachable so far. If the current index goes beyond it, the last index cannot be reached.
4. **Activity Selection:** Sort by finishing time and always select the next activity that starts after the last selected activity finishes.
5. **Fractional Knapsack:** Sort by value per unit weight and take the most valuable available weight first. A fraction of an item is allowed.
6. **Job Sequencing:** Process jobs by descending profit and place each job in the latest free slot not exceeding its deadline.

## Important assumptions

- **Assign Cookies:** Greed factors and cookie sizes are non-negative integers. Each child and each cookie can be used at most once.
- **Lemonade Change:** Every lemonade costs $5. Customers pay only with $5, $10, or $20 bills.
- **Jump Game I:** Jump lengths are non-negative. An empty array returns false; an array with one element returns true.
- **Activity Selection:** An activity ending at time t can be followed by one starting at time t.
- **Fractional Knapsack:** Weights must be greater than zero; values and capacity must be non-negative. This is the fractional version, not 0/1 knapsack.
- **Job Sequencing:** Every job takes exactly one unit of time. Deadlines and profits must be non-negative. The output is `numberOfJobs totalProfit`.

## Run one program

Copy only the selected file's code into `Program.cs` in a console project and run:

```bash
dotnet run
```

Do not compile all six files together because each intentionally contains its own `Main()`.

## Verification status

- [x] All 3 Greedy questions from the Blackbook added.
- [x] 3 additional standard greedy problems added.
- [x] Every source file checked for a `Main()` entry point, balanced braces and unfinished placeholders.
- [x] Sample cases and input formats documented.
- [x] Original versions passed the regression suite; fresh verification of the simplified versions is pending.

## Simplified exam-style revision

All six programs use the requested Solution/Main structure. Shorter variables and direct loops remove redundant counters and branches. Activity, Item and Job classes are retained to keep related fields together when sorting. The greedy strategies, time complexities and output conventions remain unchanged. Jump Game retains long arithmetic to avoid overflow, and knapsack uses invariant culture for decimal input/output and rejects non-finite numeric inputs. Token-count checks use long arithmetic for combined lengths. Whitespace-separated input is read to EOF (Ctrl+Z then Enter on Windows, Ctrl+D on Unix for interactive use). Algorithmic space excludes input-token storage. Existing regression tests are unchanged; fresh CI verification is pending.
