# 03 — Strings

Source: `DSA BLACKBOOK.pdf`, questions 53–64 (12 questions).

## Coding style

- Every question is a separate, complete C# console program.
- Every file uses `class Solution` and `static void Main(string[] args)`; run one file at a time.
- Read strings using `Console.ReadLine()`; Q56 reads whitespace-separated words using `Console.In.ReadToEnd()`.
- No sample values are hardcoded and no unnecessary prompts are printed.
- Comments explain the important steps and time/space complexity.
- The solutions use beginner-friendly loops, conditions, arrays, dictionaries and sliding windows.

## Completed questions

| File | Problem |
|---|---|
| Q53 | Reverse a String |
| Q54 | Palindrome Check |
| Q55 | Largest Odd Number in a String |
| Q56 | Longest Common Prefix |
| Q57 | Isomorphic Strings |
| Q58 | Rotate String |
| Q59 | Valid Anagram |
| Q60 | Sort Characters by Frequency |
| Q61 | Longest Substring Without Repeating Characters |
| Q62 | Longest Substring With At Most K Distinct Characters |
| Q63 | Minimum Window Substring |
| Q64 | Number of Substrings Containing All Three Characters (a, b, c) |

## Input formats

- Q53, Q54, Q55, Q60, Q61 and Q64: one string on the first line.
- Q56: number of strings `n`, followed by `n` words. Words may be separated by spaces or new lines.
- Q57, Q58 and Q59: first string on one line and second string on the next line.
- Q62 and Q63: string `s` on the first line; integer `k` (Q62) or string `t` (Q63) on the second line.

## Running one question

Copy only the selected file's code into `Program.cs` in a .NET console project and run:

```bash
dotnet run
```

Do not compile all 12 files together because each file intentionally contains its own `Main()`.

## Important implementation notes

- Q53: C# strings are immutable. The program converts the input to a `char[]` and reverses that array in place. The reversal uses O(1) extra space; converting the input string to a character array requires O(n) memory.
- Q54: The check is case-sensitive and compares the exact input. It does not remove spaces or punctuation.
- Q55: The number is never converted to `int` or `long`, so very large numeric strings are supported. If no odd digit exists, the program prints an empty line.
- Q57: Both forward and reverse mappings are checked so two source characters cannot map to the same target character.
- Q60: Characters are sorted by decreasing frequency. Equal-frequency characters are sorted in ascending character order. Output is shown as a bracketed list.
- Q63: Character frequencies are respected, so repeated characters in `t` must also appear the required number of times in the selected window.
- Q64: The input must contain only `a`, `b` and `c`. A `long` stores the answer because the substring count can exceed the range of `int`.

## Simplified exam-style revision

All 12 programs keep input, logic and output in Main, use shorter variable names, and retain the original output formatting and algorithms. Q56 preserves whitespace-separated input; finish input with Ctrl+Z then Enter on Windows or Ctrl+D on Unix when running interactively. Other questions use ordinary line input. Valid exam input is assumed, so malformed numeric input in Q56/Q62 may throw. The regression suite is unchanged; fresh CI verification is pending.
