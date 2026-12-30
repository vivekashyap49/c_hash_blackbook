# 05 — Singly Linked List

Source: `DSA BLACKBOOK.pdf`, pages 56–57.

The Blackbook lists the CRUD operations for a singly linked list and six logical problems. This folder contains a separate, complete C# console program for each listed operation/problem, plus common interview extensions.

## Coding style

- Every `.cs` file uses `class Solution` and `static void Main(string[] args)` with a small `Node` class.
- Run or compile only one question file at a time.
- Input numbers may be separated by spaces or new lines.
- No sample values are hardcoded and no decorative input prompts are printed.
- Every solution uses a custom `Node` class with `Data` and `Next`.
- Positions for insertion/deletion and Kth-from-end are 1-based.
- Cycle indices are 0-based; `-1` means no cycle.
- Comments explain the main logic and time/space complexity.

## Completed programs

### Core operations from the Blackbook

| File | Problem | Time complexity |
|---|---|---:|
| Q01 | Create and Traverse a Singly Linked List | O(n) |
| Q02 | Insert at Head | O(1) after list creation |
| Q03 | Insert at Tail | O(1) after list creation with tail pointer |
| Q04 | Insert at Kth Position | O(n) |
| Q05 | Delete Head | O(1) |
| Q06 | Delete Tail | O(n) |
| Q07 | Delete Kth Node | O(n) |
| Q08 | Delete First Node With Value X | O(n) |

### Logical questions from the Blackbook

| File | Problem | Time complexity |
|---|---|---:|
| Q09 | Reverse a Linked List | O(n) |
| Q10 | Find Middle Node | O(n) |
| Q11 | Delete Middle Node | O(n) |
| Q12 | Check Whether a Linked List Is a Palindrome | O(n) |
| Q13 | Find Intersection of Two Linked Lists | O(n + m) |
| Q14 | Detect a Cycle in a Linked List | O(n) |

### Additional interview practice

| File | Problem | Time complexity |
|---|---|---:|
| Q15 | Find the Starting Node of a Cycle | O(n) |
| Q16 | Find the Length of a Cycle | O(n) |
| Q17 | Remove a Cycle | O(n) |
| Q18 | Remove Duplicates From a Sorted Linked List | O(n) |
| Q19 | Merge Two Sorted Linked Lists | O(n + m) |
| Q20 | Find the Kth Node From the End | O(n) |

## Input formats

Enter raw values, without labels, commas or square brackets.

| Question | Input |
|---|---|
| Q01 | `n`, then n node values. |
| Q02 | `n`, n node values, then the new value. |
| Q03 | `n`, n node values, then the new value. |
| Q04 | `n`, n node values, then `k x` (1-based insertion position and value). |
| Q05 | `n`, then n node values. |
| Q06 | `n`, then n node values. |
| Q07 | `n`, n node values, then `k` (1-based deletion position). |
| Q08 | `n`, n node values, then target value `x`. Only the first matching node is deleted. |
| Q09 | `n`, then n node values. |
| Q10 | `n`, then n node values. |
| Q11 | `n`, then n node values. |
| Q12 | `n`, then n node values. |
| Q13 | `a b c`; a values unique to list A; b values unique to list B; c values in the shared tail. |
| Q14–Q17 | `n`, n node values, then `cycleIndex` (0-based; -1 means no cycle). |
| Q18 | `n`, then n values in non-decreasing order. |
| Q19 | `n`, n sorted values for list A, `m`, then m sorted values for list B. |
| Q20 | `n`, n node values, then `k` (1-based from the end). |

## Examples

### Insert at Kth position (Q04)

Input:
```text
4
10 20 30 40
3 25
```

Output:
```text
10 20 25 30 40
```

### Find the middle (Q10)

Input:
```text
4
10 20 30 40
```

Output:
```text
30
```

For an even-sized list, this folder consistently uses the **second middle** node.

### Intersection (Q13)

Input:
```text
2 3 2
4 1
5 6 7
8 9
```

Output:
```text
8
```

The lists are A = 4 → 1 → 8 → 9 and B = 5 → 6 → 7 → 8 → 9. The final two nodes are the same node objects shared by both lists.

### Cycle detection (Q14)

Input:
```text
5
10 20 30 40 50
2
```

Output:
```text
true
```

The tail points back to the node at zero-based index 2 (value 30).

## Important implementation decisions

1. **Positions:** Insert/delete positions are 1-based. Invalid positions print `INVALID POSITION`.
2. **Middle node:** For an even-sized list, Q10 returns the second middle node. Q11 deletes that same second middle node.
3. **Palindrome:** Q12 reverses the second half temporarily, compares both halves, and restores the original links before returning.
4. **Intersection:** Q13 compares node references, not just values. Its input format creates a genuinely shared tail so the test represents a real Y-shaped intersection.
5. **Cycle input:** Q14–Q17 build a cycle by connecting the tail to the node at the given zero-based index. Use -1 for an ordinary linear list.
6. **Delete by value:** Q08 deletes only the first occurrence of X. If X is not present, the original list is printed.
7. **Sorted-list problems:** Q18 and Q19 validate that their input lists are sorted before performing the operation.
8. **Memory:** The input list itself uses O(n) space. The algorithmic extra space for reversal, middle, palindrome comparison, cycle detection, cycle removal and Kth-from-end is O(1), except where the test harness stores node references to construct a cycle.

## Run one program

Copy only the selected file's code into `Program.cs` in a console project and run:

```bash
dotnet run
```

Do not compile all 20 files together: each one intentionally has its own `Main()`.

## Verification status

- [x] 20 standalone C# source files created in the repository.
- [x] Every source file checked for an entry point, balanced braces and unfinished placeholders.
- [x] Edge cases and input conventions documented.
- [x] Original versions passed the full regression suite. The simplified revision awaits fresh CI verification.

## Simplified exam-style revision

All 20 programs now use direct numeric parsing in Main, with inline list construction and traversal for straightforward operations. Helpers are retained only for palindrome reversal and repeated construction of two lists (Q12, Q13 and Q19). Output formats, node-reference intersection, Floyd cycle detection, cycle-index conventions, sorted-list checks and original algorithms are preserved. Well-formed numeric exam input is assumed; malformed or missing input may throw. Input accepts whitespace-separated tokens using Console.In.ReadToEnd(); when entering input interactively, finish with Ctrl+Z then Enter on Windows or Ctrl+D on Unix. The stated auxiliary algorithm space excludes the input tokens, constructed nodes and any setup arrays. The regression suite remains unchanged and fresh CI verification is pending.
