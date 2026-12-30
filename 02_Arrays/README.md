# 02 — Arrays

Source: `DSA BLACKBOOK.pdf`, pages 10–28, questions 17–52 (36 questions).

## Coding style

- Every question is a separate, complete C# console program.
- Each file uses `class Solution` and `static void Main(string[] args)`; compile/run one question file at a time.
- Input is read from standard input. Numbers may be separated by spaces or new lines.
- No sample values are hardcoded and no extra prompts are printed.
- The code uses beginner-friendly loops, conditions, arrays, dictionaries and lists.
- Comments explain the main steps and time/space complexity.
- `long` and `BigInteger` are retained where needed to avoid overflow.

## Completed questions

| File | Problem |
|---|---|
| Q17 | Sum of Array Elements |
| Q18 | Count Odd Numbers |
| Q19 | Check Whether Array Is Sorted |
| Q20 | Reverse an Array In Place |
| Q21 | Highest Occurring Element (smallest value wins a tie) |
| Q22 | Second Highest Occurring Element (next lower frequency level; smallest value wins a tie) |
| Q23 | Linear Search (first index) |
| Q24 | Largest Element |
| Q25 | Second Largest Distinct Element |
| Q26 | Maximum Consecutive Ones |
| Q27 | Left Rotate by One |
| Q28 | Left Rotate by K |
| Q29 | Move Zeros to the End |
| Q30 | Remove Duplicates from Sorted Array |
| Q31 | Find Missing Number from 0 to N |
| Q32 | Union of Two Sorted Arrays |
| Q33 | Intersection of Two Sorted Arrays (common duplicate occurrences are preserved) |
| Q34 | Leaders in an Array |
| Q35 | Rearrange by Sign (positive first; preserve relative order) |
| Q36 | Spiral Matrix |
| Q37 | Pascal's Triangle Value |
| Q38 | Rotate Square Matrix 90 Degrees Clockwise |
| Q39 | Two Sum (indices) |
| Q40 | Three Sum |
| Q41 | Sort 0s, 1s and 2s |
| Q42 | Kadane's Algorithm |
| Q43 | Next Permutation |
| Q44 | Majority Element I (> n/2) |
| Q45 | Majority Element II (> n/3) |
| Q46 | Repeating and Missing Number |
| Q47 | Maximum Product Subarray |
| Q48 | Merge Two Sorted Arrays |
| Q49 | Longest Consecutive Sequence |
| Q50 | Longest Subarray with Sum K |
| Q51 | Count Subarrays with Sum K |
| Q52 | Maximum Points from Cards |

## Input examples

For a normal one-array question:

```text
5
1 2 3 4 5
```

For a question with a target:

```text
5
1 6 2 10 3
7
```

For two sorted arrays (Q32/Q33):

```text
5
1 2 3 4 5
3
1 2 7
```

For a matrix (Q36/Q38), enter dimensions first, then matrix values row by row.

For Q48, enter `m`, `n`, the first `m` actual values, and then the `n` values of the second array. The program creates the extra `n` positions in the first array itself.

## Running one question

These files are independent programs. In a .NET project, copy only the selected question file's code into `Program.cs`, then run:

```bash
dotnet run
```

Do not compile all 36 files together because each file intentionally contains its own `Main()`.

## Notes on interpretation

- Q19 checks non-decreasing order, so equal adjacent values are allowed.
- Q22 uses the next lower frequency level as the second-most-frequent level. This follows the blackbook example `[4, 4, 5, 5, 6, 7] -> 6`.
- Q30 prints the unique-element count, as requested. The first `k` positions of the in-memory array contain the unique values.
- Q33 includes a value as many times as it occurs in both arrays.
- Q35 follows the stated condition: equal numbers of positive and negative values, starting with a positive value. Zero is not part of the stated input.
- Q48 reads the actual `m` values of the first array; the extra `n` positions are created by the program.

## Simplified exam-style revision

All 36 programs now keep their input parsing, algorithm and output inside Main. Redundant ReadInt, ReadArray and PrintArray methods have been removed. The existing algorithms, input token order, output formats and numeric safeguards are preserved. Input uses Console.In.ReadToEnd().Split(...) so spaces and new lines both work; online judges supply EOF automatically. For interactive input, finish with Ctrl+Z then Enter on Windows or Ctrl+D on Unix. Programs assume well-formed numeric input. Algorithmic auxiliary-space comments exclude input parsing and output storage unless otherwise stated; the token array itself uses memory proportional to input size. The existing regression suite is unchanged. CI verification of this rewrite is pending.
