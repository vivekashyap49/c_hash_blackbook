# 09 — 2026 Batch Latest Questions

Source: `DSA BLACKBOOK.pdf`, pages 58–64.

This folder contains all seven questions listed in the 2026 Batch Latest Questions section. Every solution is a standalone C# console program written in a beginner-friendly style.

## Coding style

- Every `.cs` file uses `class Solution` and `static void Main(string[] args)`.
- Read input from standard input; no sample values are hardcoded.
- Print only the requested result (except where the Blackbook example specifies labels).
- Comments explain the approach and complexity.
- Run one file at a time. Do not compile all seven together because they each contain an entry point.
- Where the Blackbook statement is ambiguous, the chosen interpretation is documented below.

## Completed questions

| File | Blackbook problem | Time complexity |
|---|---|---:|
| Q01 | Longest Palindromic Substring | O(n²) |
| Q02 | GCD-Based Discount Optimization | O(n log(maxPrice)) |
| Q03 | Perfect-Square Digit Sum Number | O(n) to print n digits |
| Q04 | Matrix Maximum Element — Position and Minimum Swaps | O(rows × columns) |
| Q05 | Circular Array — Vanished Kriyas | O(1) |
| Q06 | Encoding–Decoding | O(n) in the number of characters/tokens |
| Q07 | String Encryption Using Key Character | O(n + m) |

## Input formats and sample cases

### Q01 — Longest Palindromic Substring

Input: one string on a single line.

Input:
```text
babad
```

Output:
```text
bab
```

`aba` is also a valid longest answer. This implementation keeps the first maximum-length answer found while scanning centers from left to right.

### Q02 — GCD-Based Discount Optimization

Input: n, followed by n positive item prices.

Input:
```text
3
50 100 150
```

Output:
```text
1 250
```

The output contains the selected item index (1-based), followed by the minimum total cost. All items are equally optimal because the total after applying the discount is always:

```text
minimum total = sum of prices - GCD of all prices
              = 300 - 50
              = 250
```

The program chooses the first item as one valid optimal choice.

### Q03 — Perfect-Square Digit Sum Number

Input: number of digits n (positive integer).

Input:
```text
3
```

Output:
```text
100
```

Digit-square sum: 1² + 0² + 0² = 1, which is a perfect square. Any valid n-digit number is accepted by the problem, so this simple construction works for every positive n.

### Q04 — Matrix Maximum Element: Position and Minimum Swaps

Input: rows and columns, followed by all matrix values in row-major order.

Input:
```text
3 3
10 5 7
11 6 1
4 3 2
```

Output:
```text
1 (1,0)
```

The original position is 0-based. The center is (rows / 2, columns / 2) using integer division. The number of moves is Manhattan distance:

```text
abs(maxRow - centerRow) + abs(maxColumn - centerColumn)
```

If the maximum appears more than once, the program selects the first occurrence in row-major order.

### Q05 — Circular Array: Vanished Kriyas

Input: n and selected kriya x (1-based).

Input:
```text
10 1
```

Output:
```text
2
```

The two distinct neighbours of kriya 1 are kriya 10 and kriya 2.

Boundary assumptions:
- n = 1: zero other kriyas vanish.
- n = 2: there is one distinct neighbour; left and right refer to the same other kriya.
- n >= 3: two distinct neighbours vanish.

### Q06 — Encoding and Decoding

The same program detects whether the input is a word or a sequence of numeric tokens.

Encoding input:
```text
hello
```

Encoding output:
```text
28 25 212 212 15
```

Decoding input:
```text
28 25 212 212 15
```

Decoding output:
```text
hello
```

**Important interpretation:** The example shows that the character `2` is prefixed to the alphabetical position for every letter except the last. For example, h (position 8) becomes token `28`, and l (position 12) becomes `212`. This is prefixing, not arithmetic addition of 2. Decoding removes that leading `2`. The last token is the position itself.

Decoded output is lowercase because the encoding does not preserve original letter case.

### Q07 — String Encryption Using Key Character

Input uses four lines:
1. Number of available key characters.
2. The key-character list, either space-separated or joined (e.g. `A U T Y` or `AUTY`).
3. Selected key character.
4. Uppercase plaintext string.

Input:
```text
4
A U T Y
T
CAT
```

Output:
```text
Key: 20
Encrypted: 23 21 40
```

The selected character must appear in the supplied list. A=1, B=2, ..., Z=26. Each plaintext letter's position is added to the selected character's key.

## Important observations and assumptions

1. **Q01:** Uses expand-around-center. Palindromes may have odd or even lengths. Character comparison is case-sensitive. The input is treated as the raw string line.
2. **Q02:** The discount is the GCD of all prices. Since the same discount is subtracted exactly once, every item choice produces the same total. The program prints index 1 as one optimal choice. Prices must be positive.
3. **Q03:** The problem asks for any valid n-digit number. The construction `1` followed by n−1 zeroes always works because the sum of squared digits is exactly 1.
4. **Q04:** The Blackbook calls each one-cell movement a swap. The minimum is therefore Manhattan distance, not the number of arbitrary pairwise exchanges. Coordinates are 0-based, matching the example.
5. **Q04 ties:** If multiple cells contain the maximum, the first row-major occurrence is reported.
6. **Q05:** For n=2, the left and right neighbours are the same distinct kriya. The implementation counts distinct vanished kriyas. The usual problem constraints may use n >= 3; this edge-case convention is explicitly documented.
7. **Q06:** The written phrase “2 + alphabetical position” is ambiguous, but the supplied example `hello → 28 25 212 212 15` demonstrates prefixing the digit 2. The solution follows the example.
8. **Q06 case:** The numeric encoding cannot preserve uppercase/lowercase, so decoding returns lowercase.
9. **Q07:** The selected character must be present in the supplied key-character list. The plaintext accepts English letters only; lowercase input is converted to uppercase before encryption.

## Run one program

Copy only the selected file into `Program.cs` in a console project, or use a .NET SDK that supports running a single source file:

```bash
dotnet run
```

Do not compile all seven source files together because each file intentionally contains its own `Main()`.

## Verification status

- [x] All 7 questions from pages 58–64 have standalone C# source files.
- [x] Input and output formats documented with the Blackbook examples.
- [x] Ambiguous problem statements and edge-case assumptions documented.
- [x] Static source checks: Main method, balanced braces, standard-input usage, and no unfinished placeholders.
- [x] Original versions passed the regression suite; fresh verification of the simplified versions is pending.

## Simplified exam-style revision

All seven programs now keep input, logic and output inside Main. Removed unnecessary helpers, preserved the sample-based interpretations and output formats, and retained BigInteger for the GCD-discount total. The numeric token inputs and Q06 use Console.In.ReadToEnd(); finish interactive input with Ctrl+Z then Enter on Windows or Ctrl+D on Unix. Q01, Q03 and Q07 use ordinary line input. The regression suite is unchanged; fresh CI verification is pending.
