# 06 — Doubly Linked List

Source: `DSA BLACKBOOK.pdf`, page 56.

The Blackbook lists nine doubly linked list operations. This folder implements all nine as independent C# console programs and adds three common interview exercises.

## Coding style

- Every `.cs` file uses `class Solution`, `static void Main(string[] args)` and a small `Node` class.
- Run or compile only one question file at a time.
- Input values may be separated by spaces or new lines.
- No sample values are hardcoded and no decorative input prompts are printed.
- Each node stores `Data`, `Prev` and `Next`.
- Positions are 1-based.
- Sorted-list problems validate their input.
- Comments explain the logic and time/space complexity.

## Completed programs

### Core operations from the Blackbook

| File | Problem | Time complexity |
|---|---|---:|
| Q01 | Create and Traverse a Doubly Linked List (forward and backward) | O(n) |
| Q02 | Delete the First Node With Value X | O(n) search; O(1) unlink |
| Q03 | Insert at the Kth Position | O(n) |
| Q04 | Convert an Array to a Doubly Linked List | O(n) |
| Q05 | Delete Head | O(1) after list creation |
| Q06 | Delete Tail | O(1) after list creation with tail reference |
| Q07 | Delete Kth Element | O(n) |
| Q08 | Insert Before Head | O(1) after list creation |
| Q09 | Insert Before Tail | O(1) after list creation with tail reference |

### Additional interview practice

| File | Problem | Time complexity |
|---|---|---:|
| Q10 | Reverse a Doubly Linked List In Place | O(n) |
| Q11 | Find Unique Pairs With a Given Sum in a Sorted DLL | O(n) |
| Q12 | Remove Duplicates From a Sorted DLL | O(n) |

## Input formats

Enter raw values, without labels, commas or square brackets.

| Question | Input |
|---|---|
| Q01 | `n`, then n node values. Prints both forward and backward traversal. |
| Q02 | `n`, n node values, then target value `x`. Deletes only the first matching node. |
| Q03 | `n`, n node values, then `k x` (1-based insertion position and value). Valid k: 1 to n+1. |
| Q04 | `n`, then n array elements. Builds a DLL and prints both directions. |
| Q05 | `n`, then n node values. |
| Q06 | `n`, then n node values. |
| Q07 | `n`, n node values, then `k` (1-based deletion position). Valid k: 1 to n. |
| Q08 | `n`, n node values, then the new value. |
| Q09 | `n`, n node values, then the new value. An empty list has no tail, so it prints `INVALID POSITION`. |
| Q10 | `n`, then n node values. |
| Q11 | `n`, n sorted values in non-decreasing order, then target sum. |
| Q12 | `n`, then n sorted values in non-decreasing order. |

## Examples

### Create and traverse (Q01)

Input:
```text
3
10 20 30
```

Output:
```text
Forward: 10 20 30
Backward: 30 20 10
```

### Insert at Kth position (Q03)

Input:
```text
3
10 20 40
3 30
```

Output:
```text
10 20 30 40
```

### Delete the Kth element (Q07)

Input:
```text
4
10 20 30 40
2
```

Output:
```text
10 30 40
```

### Insert before tail (Q09)

Input:
```text
3
10 20 40
30
```

Output:
```text
10 20 30 40
```

### Reverse a DLL (Q10)

Input:
```text
4
10 20 30 40
```

Output:
```text
40 30 20 10
```

### Find pairs with target sum (Q11)

Input:
```text
6
1 2 3 4 5 6
7
```

Output:
```text
1 6
2 5
3 4
```

### Remove duplicates (Q12)

Input:
```text
7
1 1 2 2 2 3 4
```

Output:
```text
1 2 3 4
```

## Important implementation decisions

1. **DLL links:** For every adjacent pair A and B, both directions must agree: `A.Next == B` and `B.Prev == A`.
2. **Head invariant:** The head node's `Prev` must always be `null`.
3. **Tail invariant:** The tail node's `Next` must always be `null`.
4. **Deletion by value (Q02):** The source says only “Deletion in DLL”; it does not specify a key/position rule. This implementation makes the operation concrete by deleting the first node whose value equals X. Q07 separately handles deletion by 1-based position.
5. **Insertion (Q03):** The source says only “Insertion in DLL”; this implementation uses the general 1-based Kth-position operation. Q08 and Q09 separately cover insertion before head and before tail.
6. **Before tail (Q09):** The new node is inserted immediately before the existing last node; it does not replace the tail.
7. **Sorted input (Q11/Q12):** Both programs reject decreasing input. Q11 prints each distinct value pair once.
8. **Complexity:** Building the list from input takes O(n). Operations described as O(1) refer to the pointer changes after the relevant node or tail has already been located.

## Run one program

Copy only the selected file's code into `Program.cs` in a console project and run:

```bash
dotnet run
```

Do not compile all 12 files together: each intentionally contains its own `Main()`.

## Verification status

- [x] 12 standalone C# source files added to the repository.
- [x] Every source file checked for a `Main()` entry point, balanced braces and unfinished placeholders.
- [x] Input conventions, boundary behavior and examples documented.
- [x] Original versions passed the full regression suite. The simplified revision awaits fresh CI verification.

## Simplified exam-style revision

All 12 programs now keep input parsing, list construction, pointer changes and output inside Main. No ReadInt, PrintList or StringBuilder helpers remain. Both Prev and Next links and head/tail invariants are maintained. Q04 still constructs an array before converting it to a list. Q11 retains the duplicate-group crossing checks, uses long for the sum, and prints each unique pair directly. Input and output conventions and regression cases are unchanged for well-formed exam inputs; missing or nonnumeric tokens may throw. Whitespace-separated input is read to EOF (Ctrl+Z then Enter on Windows, Ctrl+D on Unix for interactive use). Algorithmic auxiliary space excludes input tokens and constructed nodes. Fresh CI verification is pending.
