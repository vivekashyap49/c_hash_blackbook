# 2026 Batch Latest Questions — C# Notes

These notes explain all seven questions from the Blackbook's 2026 Batch Latest Questions section.

## Q01. Longest Palindromic Substring

### Meaning

A palindrome reads the same from left to right and right to left.

Examples:
- `madam`
- `racecar`
- `abba`

A substring must be continuous. It is not enough to choose characters from different positions.

### Approach: Expand Around Center

Every palindrome has a center:
- Odd length: one middle character, such as `aba`.
- Even length: a gap between two middle characters, such as `abba`.

For every possible center:
1. Set left and right pointers around the center.
2. While both pointers are valid and characters match, expand outward.
3. Calculate the palindrome length.
4. Save the longest substring found so far.

### Important C# syntax

```csharp
text.Substring(startIndex, length)
```

This returns a substring beginning at `startIndex` with the given length.

### Complexity

- Time: O(n²)
- Extra space: O(1), excluding the result.

A more advanced Manacher's algorithm can solve this in O(n), but expand-around-center is simpler and suitable for learning.

## Q02. GCD-Based Discount Optimization

### Meaning

Given item prices, calculate the GCD of all prices. The GCD is the discount amount. Apply this discount to exactly one item and determine which item minimizes the total cost.

### Key mathematical observation

Let the original total be:

```text
S = P1 + P2 + ... + Pn
D = GCD(P1, P2, ..., Pn)
```

If the discount is applied to item i, the new total is:

```text
S - Pi + (Pi - D) = S - D
```

The item price cancels out. Therefore, the new total is the same regardless of which item receives the discount.

**Conclusion:** Every item is an optimal choice. The solution chooses the first item (1-based index 1) and prints the chosen index followed by the minimum total cost. For prices 50, 100, 150, the output is `1 250`.

### Euclidean Algorithm for GCD

```csharp
static long FindGCD(long a, long b)
{
    while (b != 0)
    {
        long remainder = a % b;
        a = b;
        b = remainder;
    }

    return a;
}
```

Example:

```text
GCD(100, 150)
= GCD(150, 100)
= GCD(100, 50)
= GCD(50, 0)
= 50
```

### Complexity

- Time: O(n log(maxPrice))
- Auxiliary space: O(1).

## Q03. Perfect-Square Digit Sum Number

### Meaning

Generate any n-digit number such that the sum of the squares of its digits is a perfect square.

### Simple construction

Choose:

```text
1 followed by n - 1 zeroes
```

Example for n = 4:

```text
Number = 1000
Digit-square sum = 1² + 0² + 0² + 0²
                 = 1
                 = 1²
```

This works for every positive n.

### Why StringBuilder?

A generated number may contain many digits. It is safer to build it as text instead of converting it into an integer, because a large n-digit number may exceed the range of `int` or `long`.

```csharp
StringBuilder result = new StringBuilder();
result.Append('1');

for (int i = 1; i < n; i++)
    result.Append('0');
```

### Complexity

- Time: O(n)
- Extra space: O(n).

## Q04. Matrix Maximum Element — Position and Minimum Swaps

### Meaning

Find the maximum element in a matrix, report its original position, and calculate the minimum number of one-cell movements required to move it to the matrix center.

Allowed movement:
- Up
- Down
- Left
- Right

### Center of matrix

For zero-based indexing:

```text
centerRow = rows / 2
centerColumn = columns / 2
```

Integer division is used.

### Manhattan distance

Each move changes either the row or the column by exactly one.

Therefore:

```text
minimumMoves =
    abs(maxRow - centerRow) +
    abs(maxColumn - centerColumn)
```

Example:

```text
Matrix:
10  5  7
11  6  1
 4  3  2

Maximum = 11
Position = (1, 0)
Center = (1, 1)

Moves = |1 - 1| + |0 - 1|
      = 0 + 1
      = 1
```

### Important distinction

This is not the usual arbitrary swap problem where two matrix elements can be exchanged in one operation. The Blackbook explicitly says that the maximum moves exactly one cell per swap, so Manhattan distance is the correct measure.

### Complexity

- Time: O(rows × columns)
- Extra space: O(1), excluding input storage.

## Q05. Circular Array — Vanished Kriyas

### Meaning

There are n kriyas numbered from 1 to n in a circle. When kriya x is selected, its immediate left and right neighbours vanish.

### Circular neighbours

For an internal kriya:

```text
left neighbour  = x - 1
right neighbour = x + 1
```

For the first kriya:

```text
left neighbour  = n
right neighbour = 2
```

For the last kriya:

```text
left neighbour  = n - 1
right neighbour = 1
```

For n >= 3, exactly two distinct kriyas vanish.

### Edge cases

- n = 1: no other kriya exists, so zero distinct kriyas vanish.
- n = 2: left and right refer to the same other kriya, so one distinct kriya vanishes.
- n >= 3: two distinct kriyas vanish.

The program validates that 1 <= x <= n.

### Complexity

- Time: O(1)
- Extra space: O(1).

## Q06. Encoding and Decoding

### Alphabetical positions

```text
a = 1
b = 2
c = 3
...
z = 26
```

### Encoding rule from the example

For every character except the last, prefix the alphabetical position with the digit `2`.

For the last character, use the alphabetical position directly.

Example: `hello`

| Letter | Position | Encoded token |
|---|---:|---:|
| h | 8 | 28 |
| e | 5 | 25 |
| l | 12 | 212 |
| l | 12 | 212 |
| o | 15 | 15 |

Encoded output:

```text
28 25 212 212 15
```

### Decoding rule

- For every token except the last, remove its first character `2`.
- For the last token, use the token directly.
- Convert the resulting position into a lowercase letter.

Example:

```text
28 -> 8  -> h
25 -> 5  -> e
212 -> 12 -> l
212 -> 12 -> l
15 -> 15 -> o
```

### Important clarification

The statement says “2 + alphabetical position”, but its example shows concatenation/prefixing, not arithmetic addition. For example, h has position 8 and is shown as 28, not 10. This implementation follows the example.

### Complexity

- Time: O(n)
- Extra space: O(n) for tokens/result.

## Q07. String Encryption Using Key Character

### Meaning

A character is selected from a given list. Its alphabetical position becomes the encryption key.

```text
A = 1, B = 2, ..., Z = 26
```

For each plaintext letter:

```text
encryptedValue = letterPosition + key
```

### Example

Available characters:

```text
A U T Y
```

Selected character: T

```text
Key = 20
Plaintext = CAT
```

Calculation:

| Letter | Position | Key | Encrypted value |
|---|---:|---:|---:|
| C | 3 | 20 | 23 |
| A | 1 | 20 | 21 |
| T | 20 | 20 | 40 |

Output:

```text
Key: 20
Encrypted: 23 21 40
```

The selected key character must exist in the provided list.

### Complexity

Let n be the number of available key characters and m be the plaintext length.

- Time: O(n + m) for list validation and encryption.
- Extra space: O(n + m) for the stored list and encrypted values.

## C# concepts used in this folder

| Concept | Use |
|---|---|
| `Console.ReadLine()` | Read a single line |
| `Console.In.ReadToEnd()` | Read all standard input |
| `Split()` | Separate space/newline-delimited input |
| `int.TryParse()` | Safely convert text to integer |
| `long.TryParse()` | Safely convert larger integer values |
| `StringBuilder` | Build a large output string |
| `Substring()` | Remove the encoding prefix |
| `char.ToLowerInvariant()` | Normalize a letter to lowercase |
| `char.ToUpperInvariant()` | Normalize a letter to uppercase |
| `Math.Abs()` | Calculate absolute row/column distance |
| `List<T>` | Store variable-length values |
| Euclidean algorithm | Calculate GCD |

## Common mistakes

- Confusing a substring with a subsequence in the palindrome problem.
- Forgetting even-length palindrome centers such as `abba`.
- Assuming one particular item is better for the GCD discount; algebra shows every item gives the same total.
- Converting a very long generated number to `int` or `long` instead of using `StringBuilder`.
- Using 1-based matrix coordinates when the example uses 0-based coordinates.
- Calculating Manhattan distance using only rows or only columns.
- Forgetting wrap-around neighbours in a circular array.
- Counting the same neighbour twice when n = 2.
- Treating the encoding prefix as arithmetic addition instead of following the supplied example.
- Forgetting that the final encoding token has no prefix.
- Forgetting to check whether the selected key character exists in the provided list.
- Forgetting that encrypted values can be greater than 26.

## Quick complexity revision

| Question | Time | Extra Space |
|---|---:|---:|
| Longest Palindromic Substring | O(n²) | O(1) |
| GCD Discount Optimization | O(n log(maxPrice)) | O(1) |
| Perfect-Square Digit Sum Number | O(n) | O(n) |
| Matrix Maximum and Minimum Moves | O(rows × columns) | O(1) |
| Vanished Kriyas | O(1) | O(1) |
| Encoding–Decoding | O(n) | O(n) |
| Key Character Encryption | O(n + m) | O(n + m) |
