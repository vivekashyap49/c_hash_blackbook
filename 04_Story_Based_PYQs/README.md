# 04 — Story-Based PYQs

Source: `DSA BLACKBOOK.pdf`, pages 35–56, questions Q1–Q28 (28 programs).

Every question is implemented as a separate, beginner-friendly C# console program. Each program uses `class Solution` and `static void Main(string[] args)`; compile or run only one question file at a time.

## Completed questions

| File | Problem |
|---|---|
| Q01 | Count the Difference Between `*` and `#` |
| Q02 | Count Elements Greater Than All Previous Elements |
| Q03 | First Balloon Color With Odd Frequency |
| Q04 | Merge Two Sorted Arrays |
| Q05 | Maximum Guests on a Cruise |
| Q06 | Monkeys Remaining on the Tree |
| Q07 | Custom Caesar Cipher for Letters and Digits |
| Q08 | Sort Characters According to Another Integer Array |
| Q09 | Monkeys Remaining on the Tree — Validated Version |
| Q10 | Sort Risk Levels 0, 1 and 2 |
| Q11 | Best Time to Buy and Sell Stock |
| Q12 | Count Sundays in N Days |
| Q13 | Longest Consecutive Sequence |
| Q14 | Split a String Into Exactly Three Palindromes |
| Q15 | Calculate Two-Wheelers and Four-Wheelers |
| Q16 | Row With Maximum Full Parking Spaces |
| Q17 | Washing Machine Time Estimate |
| Q18 | Doctor's Daily Income |
| Q19 | Toggle All Bits of a Number |
| Q20 | Product of Digits of an Item Code |
| Q21 | Maximum Aqua Curtains in One Box |
| Q22 | Round Table Seating With Two Indian Leaders Together |
| Q23 | Check Special Array With Alternating Parity |
| Q24 | Count Subsets With a Given Sum |
| Q25 | Count Handshakes |
| Q26 | Count Derangements for Book Exchange |
| Q27 | Count Fake-Palindrome Substrings |
| Q28 | Maximum Root-to-Leaf Sum Not Divisible by K |

## Input formats

Use plain input values, without labels, square brackets or commas. Values can be separated by spaces or new lines unless the question specifically needs a full text line.

| Question | Input |
|---|---|
| Q01 | One line: string containing only `*` and `#`. |
| Q02 | `n`, then `n` integers. |
| Q03 | `n`, then `n` one-character color tokens. |
| Q04 | `m n`, then `m` values of the first sorted array, then `n` values of the second sorted array. |
| Q05 | `T`, then `T` entering counts, then `T` leaving counts. |
| Q06 | `n m p k j` — total monkeys, bananas, peanuts, bananas per monkey, peanuts per monkey. |
| Q07 | Plaintext on line 1; non-negative key on line 2. |
| Q08 | `n`, then `n` integers of array a, then `n` single-character tokens of array b. |
| Q09 | `n k j m p` — total monkeys, bananas per monkey, peanuts per monkey, bananas, peanuts. |
| Q10 | `n`, then `n` risk values (each 0, 1 or 2). |
| Q11 | `n`, then `n` stock prices. |
| Q12 | Starting weekday (`sun`, `mon`, etc. or full name), then `N`. |
| Q13 | `n`, then `n` integers. |
| Q14 | One lowercase string. |
| Q15 | Total vehicles V on line 1; total wheels W on line 2. |
| Q16 | Rows R and columns C, then R × C matrix values. |
| Q17 | One integer weight in grams. |
| Q18 | Patient ages, one per line (or whitespace-separated); submit an empty line to stop. Maximum 20 ages. |
| Q19 | One positive integer N. |
| Q20 | One non-negative integer as a digit string. |
| Q21 | Curtain string containing only `a` and `b`; box size L on the next line. |
| Q22 | Number of members N. |
| Q23 | `n`, then `n` integers. |
| Q24 | T test cases; for each: n, n positive integers, target sum. |
| Q25 | T test cases, followed by T values of N. |
| Q26 | Number of books/students N. |
| Q27 | One uppercase string containing A–Z only. |
| Q28 | N; N positive node values; N−1 edge pairs (u v); positive divisor K. Nodes are numbered 1 to N and node 1 is the root. |

## Important source interpretations and corrections

1. **Q06 and Q09 have different input orders.** Q06 says `n m p k j`; Q09 explicitly says `n k j m p`. The two files preserve those different orders.
2. **Monkey leftovers (Q06/Q09):** Full banana portions and full peanut portions are counted separately. If either supply has a remainder, one final monkey can eat the partial leftovers together, as described in the statement. The number of monkeys eating is capped at the total number of monkeys.
3. **Q08:** A stable insertion sort is used, so characters with equal corresponding integer values keep their original order. Output includes a trailing space after every character and no newline, as requested in the source.
4. **Q12:** The Blackbook sample says `mon, 13 -> 2`. To match that sample, the program counts the starting weekday as day 0 and includes day N in the range.
5. **Q14:** The source example prints `telnet` as its third part, but `telnet` is not a palindrome. For the given input `nayannamantenet`, the valid third substring is `tenet`; the program checks that every returned part is actually a palindrome.
6. **Q15:** In addition to the source's stated constraints, the program checks that the wheel count can physically be formed using two-wheelers and four-wheelers.
7. **Q18:** The source contains both `Total Income 2000 INR` and `Total Income 2100 INR` around the sample. Calculating the listed ages (20, 30, 40, 50, 2, 3, 14) using the stated fee rules gives **2100 INR**, so the program prints 2100.
8. **Q22:** The source's examples use `2 × (N−1)!` (N=4 gives 12; N=10 gives 725760). The program follows this sample-based formula. This differs from the usual circular-permutation count when rotations are considered identical; the source does not clarify that convention.
9. **Q24:** Each array position is a separate choice. Duplicate values at different positions are counted as distinct subset choices. Modulus is 1,000,000,007.
10. **Q26:** The source requires modulus 100,000,007 (not 1,000,000,007).
11. **Q27:** Substrings are counted by their start and end positions, not deduplicated by their text. The bitmask method handles the maximum stated length of 200,000.
12. **Q28:** An iterative DFS is used to avoid recursion-depth issues for a tree of up to 100,000 nodes.

## Run one program

With a .NET 10+ SDK, run a single source file:

```bash
dotnet run --file 04_Story_Based_PYQs/Q01_Count_Star_Hash_Difference.cs
```

Alternatively, copy only the selected file into `Program.cs` in a console project and run `dotnet run`.

Do not compile all files together: every question file intentionally has its own `Main()`.

## Verification status

- [x] All 28 source files created and present in the repository.
- [x] Each file checked for a `Main()`, balanced braces and unfinished placeholders.
- [x] Known ambiguous or inconsistent source examples documented above.
- [x] Original versions passed GitHub Actions run #31; the simplified revision awaits fresh CI verification.

## Simplified exam-style revision

All 28 programs use the requested Solution/Main structure. Unnecessary input helper methods have been removed; ordinary numeric input is assumed well-formed unless an explicit validation check is retained. For whitespace-token input, `Console.In.ReadToEnd()` accepts both spaces and newlines; finish interactive input with Ctrl+Z then Enter (Windows) or Ctrl+D (Unix). Text-line questions continue using `Console.ReadLine()`, including Q18's blank-line termination. Q28 retains a small State class for iterative DFS. Q06/Q09 cap consumption without overflowing the combined portion count. Q15 computes from half the wheel count and checks physical feasibility. Q21 counts boxes without overflowing an end index. Source-specific conventions and output strings remain unchanged. Complexity comments describe algorithm memory separately from input-token storage. The original regression suite is unchanged; fresh CI verification is pending.
