# 01 — Maths

Source: DSA BLACKBOOK.pdf, pages 1–9, questions 1–16.

| File | Question | Main concept |
|---|---|---|
| Q01_Count_Digits.cs | Count all digits | Digit counting |
| Q02_Count_Odd_Digits.cs | Count odd digits | Modulo and digit traversal |
| Q03_Reverse_Number.cs | Reverse a number | Digit/string traversal |
| Q04_Palindrome_Number.cs | Palindrome number | Reverse digits |
| Q05_Largest_Digit.cs | Largest digit | Digit traversal |
| Q06_Divisors.cs | Divisors in sorted order | Divisor pairs and sorting |
| Q07_Factorial.cs | Factorial | Iteration and BigInteger |
| Q08_Armstrong_Number.cs | Armstrong number | Digit powers |
| Q09_Perfect_Number.cs | Perfect number | Proper divisors |
| Q10_Prime_Number.cs | Prime check | Trial division |
| Q11_Count_Primes_Till_N.cs | Count primes from 1 to N | Sieve of Eratosthenes |
| Q12_GCD.cs | GCD of two numbers | Euclidean algorithm |
| Q13_LCM.cs | LCM of two numbers | GCD relationship |
| Q14_Print_Primes_Till_N.cs | Print primes till N | Sieve of Eratosthenes |
| Q15_Prime_Factorisation_Queries.cs | Prime factorisation of queries | Repeated division |
| Q16_Count_Primes_In_Ranges.cs | Count primes in L–R ranges | Sieve and prefix sum |

## Input formats
- Q06: one positive integer n.
- Q15: first enter n (number of queries), then enter n positive integers. Values can be separated by spaces or new lines.
- Q16: first enter q (number of ranges), then enter q pairs L R. Values can be separated by spaces or new lines.

Q15 prints number -> [prime factors] for each query. Q16 prints one count per range.

## Edge cases
- Zero has one digit.
- Negative signs are not counted as digits.
- Negative integers are not prime, perfect, or Armstrong numbers.
- Factorial is defined for zero; negative factorial input is rejected.
- GCD and LCM support zero and negative values.
- Prime range counting ignores values below 2.

Run one .cs file at a time because each file contains its own Main method.

## Simplified exam-style revision

All 16 programs now use `class Solution` and `static void Main(string[] args)`, with the algorithm inside Main. Numeric input is assumed to follow the question's format. Domain checks (such as negative factorial) are retained; malformed or missing tokens may throw rather than being handled by lengthy validation code. Single-value questions use Console.ReadLine(); Q12, Q13, Q15 and Q16 use Console.In.ReadToEnd().Split(...) to accept numbers on any line without extra helper functions. In a local interactive terminal, finish multi-token input with EOF (Ctrl+Z then Enter on Windows, Ctrl+D on Unix). Online judges provide EOF automatically. Existing output formats and regression tests are unchanged. Sieve and prefix-sum algorithms are retained. BigInteger and long are used where needed to avoid overflow. This revision is pending CI verification.
