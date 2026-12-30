# 07 — Stack and Queue

Source: `DSA BLACKBOOK.pdf`, page 57.

The Blackbook lists four core problems. This folder contains all four as standalone C# console programs, plus seven common stack/queue interview exercises.

## Coding style

- Every `.cs` file uses `class Solution` and `static void Main(string[] args)`.
- Run or compile only one question file at a time.
- Input is read from standard input; no sample values are hardcoded.
- No decorative prompts are printed, keeping the programs suitable for online judges and TCS-style practice.
- Comments explain the main logic and time/space complexity.
- Array-based stack and queue implementations handle underflow and overflow.
- Invalid input is reported as `INVALID INPUT` where practical.

## Completed programs

### Core questions from the Blackbook

| File | Problem | Time complexity |
|---|---|---:|
| Q01 | Valid Parentheses | O(n) |
| Q02 | Next Greater Element to the Right | O(n) |
| Q03 | Asteroid Collision | O(n) |
| Q04 | Trapping Rainwater | O(n) |

### Additional interview practice

| File | Problem | Time complexity |
|---|---|---:|
| Q05 | Implement Stack Using an Array | Push/Pop/Peek O(1) |
| Q06 | Implement Circular Queue Using an Array | Enqueue/Dequeue/Front O(1) |
| Q07 | Implement Queue Using Two Stacks | Amortized O(1) enqueue/dequeue |
| Q08 | Implement Min Stack | Push/Pop/Top/GetMin O(1) |
| Q09 | Stock Span Problem | O(n) |
| Q10 | Next Smaller Element to the Right | O(n) |
| Q11 | Implement Stack Using Two Queues | Push O(n), Pop/Top O(1) |

## Input formats

Enter raw values, without labels or commas, except for command-based programs where each operation is written on its own line.

| Question | Input |
|---|---|
| Q01 | One line containing brackets such as `{[()]}`. Empty string is valid. |
| Q02 | `n`, then n integers. Finds the first strictly greater value to the right; -1 if none. |
| Q03 | `n`, then n non-zero integers. Positive moves right; negative moves left. |
| Q04 | `n`, then n non-negative heights. |
| Q05 | Capacity on line 1, command count q on line 2, then q command lines: `PUSH x`, `POP`, `PEEK`, `DISPLAY`. |
| Q06 | Capacity on line 1, command count q on line 2, then q command lines: `ENQUEUE x`, `DEQUEUE`, `FRONT`, `DISPLAY`. |
| Q07 | Command count q, then q command lines: `ENQUEUE x`, `DEQUEUE`, `FRONT`, `DISPLAY`. |
| Q08 | Command count q, then q command lines: `PUSH x`, `POP`, `TOP`, `GETMIN`, `DISPLAY`. |
| Q09 | `n`, then n non-negative stock prices. |
| Q10 | `n`, then n integers. Finds the first strictly smaller value to the right; -1 if none. |
| Q11 | Command count q, then q command lines: `PUSH x`, `POP`, `TOP`, `DISPLAY`. |

## Examples

### Q01 — Valid Parentheses

Input:
```text
{[()]}
```
Output:
```text
true
```

### Q02 — Next Greater Element

Input:
```text
4
4 5 2 10
```
Output:
```text
5 10 10 -1
```

### Q03 — Asteroid Collision

Input:
```text
3
5 10 -5
```
Output:
```text
5 10
```

### Q04 — Trapping Rainwater

Input:
```text
6
4 2 0 3 2 5
```
Output:
```text
9
```

### Q05 — Stack Using Array

Input:
```text
3
5
PUSH 10
PUSH 20
PEEK
POP
DISPLAY
```
Output:
```text
PUSHED
PUSHED
20
20
10
```

### Q06 — Circular Queue

Input:
```text
3
6
ENQUEUE 10
ENQUEUE 20
DEQUEUE
ENQUEUE 30
FRONT
DISPLAY
```
Output:
```text
ENQUEUED
ENQUEUED
10
ENQUEUED
20
20 30
```

### Q07 — Queue Using Two Stacks

Input:
```text
5
ENQUEUE 10
ENQUEUE 20
FRONT
DEQUEUE
DISPLAY
```
Output:
```text
ENQUEUED
ENQUEUED
10
10
20
```

### Q08 — Min Stack

Input:
```text
6
PUSH 5
PUSH 2
PUSH 7
GETMIN
POP
GETMIN
```
Output:
```text
PUSHED
PUSHED
PUSHED
2
7
2
```

### Q09 — Stock Span

Input:
```text
7
100 80 60 70 60 75 85
```
Output:
```text
1 1 1 2 1 4 6
```

### Q10 — Next Smaller Element

Input:
```text
4
4 8 5 2
```
Output:
```text
2 5 2 -1
```

### Q11 — Stack Using Two Queues

Input:
```text
5
PUSH 10
PUSH 20
TOP
POP
DISPLAY
```
Output:
```text
PUSHED
PUSHED
20
20
10
```

## Important implementation decisions

1. **Next Greater Element (Q02):** This folder uses the common linear version: find the first strictly greater element to the right. It is not the circular-array variant.
2. **Next Smaller Element (Q10):** Finds the first strictly smaller element to the right. Equal values do not qualify.
3. **Valid Parentheses (Q01):** Supports only `()`, `{}`, and `[]`. Any other character makes the input invalid. An empty line is considered valid.
4. **Asteroid Collision (Q03):** Zero is rejected. The comparison uses `long` for the magnitude of a negative asteroid, so `int.MinValue` is handled safely.
5. **Trapping Rainwater (Q04):** Heights must be non-negative. The total uses `long` to reduce overflow risk.
6. **Array stack (Q05):** Fixed capacity. A push on a full stack prints `OVERFLOW`; pop/peek on an empty stack prints `EMPTY`.
7. **Circular queue (Q06):** Fixed capacity and wraps around to reuse freed positions. A full enqueue prints `OVERFLOW`.
8. **Queue using two stacks (Q07):** Transfers incoming values only when the outgoing stack is empty, giving amortized O(1) dequeue.
9. **Min Stack (Q08):** Uses an auxiliary stack of minimums. Duplicate minimum values are stored too, so popping one copy does not lose the current minimum.
10. **Stack using two queues (Q11):** New values are moved to the front during PUSH, so POP and TOP are O(1).

## Run one program

Copy only the selected file's code into `Program.cs` in a console project and run:

```bash
dotnet run
```

Do not compile all 11 files together: each intentionally contains its own `Main()`.

## Verification status

- [x] 11 standalone C# source files added to the repository.
- [x] Each source file checked for a `Main()` entry point, balanced braces and unfinished placeholders.
- [x] Input conventions, boundary behavior and sample cases documented.
- [x] Original versions passed the full regression suite. Fresh CI verification of this rewrite is pending.

## Simplified exam-style revision

All 11 programs keep the algorithm and input/output in Main, without separate command wrapper classes. Array stack and circular queue still use fixed arrays; queue using stacks, minimum stack, and stack using queues still implement the required underlying structures. Q02 and Q10 use the equivalent right-to-left monotonic stack approach. Underflow, overflow, zero capacity, duplicate minimums and command validation are retained. Numeric-array problems use whitespace tokens read to EOF (Ctrl+Z then Enter on Windows, Ctrl+D on Unix for interactive use); command programs read the documented number of lines. The regression suite is unchanged; fresh CI is pending.
