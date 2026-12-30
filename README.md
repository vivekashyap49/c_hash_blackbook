# C# DSA Blackbook Solutions

Beginner-friendly, standalone C# console solutions for the questions in the attached DSA Blackbook.

## Folder structure
- 01_Maths/ — 16 questions (completed)
- 02_Arrays/ — 36 questions (completed)
- 03_Strings/ — 12 questions (completed)
- 04_Story_Based_PYQs/ — 28 questions (completed)
- 05_Singly_Linked_List/ — 20 questions (completed)
- 06_Doubly_Linked_List/ — 12 questions (completed)
- 07_Stack_and_Queue/ — 11 questions (completed)
- 08_Greedy/ — 6 questions (3 Blackbook + 3 extra; completed)
- 09_2026_Batch_Latest_Questions/ — 7 questions (completed)
- DSA BLACKBOOK.pdf — original source PDF (upload pending)

## Run one solution at a time
Every question file has its own Main method. With a .NET 10+ SDK, run one file:

    dotnet run --file 04_Story_Based_PYQs/Q01_Count_Star_Hash_Difference.cs

Or copy only the selected question's code into Program.cs in a console project and run:

    dotnet run

Do not compile every question file together because each file intentionally has its own entry point.

## Beginner-style simplification pass

Requested structure: `using System;`, `class Solution`, `static void Main(string[] args)`. Keep logic in Main for straightforward problems, use helpers/classes only when justified, assume well-formed exam input, retain essential numeric/domain safeguards and existing output formats.

- [x] 01_Maths — 16/16 rewritten; CI passed
- [x] 02_Arrays — 36/36 rewritten; CI passed
- [x] 03_Strings — 12/12 rewritten; CI passed
- [x] 04_Story_Based_PYQs — 28/28 rewritten; CI passed
- [x] 05_Singly_Linked_List — 20/20 rewritten; CI passed
- [x] 06_Doubly_Linked_List — 12/12 rewritten; CI passed
- [x] 07_Stack_and_Queue — 11/11 rewritten; CI passed
- [x] 08_Greedy — 6/6 rewritten; CI passed
- [x] 09_2026_Batch_Latest_Questions — 7/7 rewritten; CI pending

All 148 programs have now been rewritten. [Run #37](https://github.com/vivekashyap49/c_hash_blackbook/actions/runs/52715350912) passed after simplifying the first eight folders. Fresh CI verification of the complete rewrite is pending. Run #24 below is the verified baseline before simplification.

## Coding conventions
- Input is read from standard input using Console.ReadLine() or Console.In.ReadToEnd(), depending on the program.
- Output is written to standard output. No decorative prompts are printed, keeping solutions suitable for online judges and TCS NQT-style practice.
- Every solution is a complete, independent C# program.
- Code is beginner-friendly and includes comments explaining the logic and time/space complexity.
- Inputs are validated where practical.
- The PDF problem statements and examples are the primary reference. Ambiguous or incomplete statements are documented in the relevant folder README.

## Progress
- [x] Maths — 16/16 programs added
- [x] Arrays — 36/36 programs added
- [x] Strings — 12/12 programs added
- [x] Story-Based PYQs — 28/28 programs added
- [x] Singly Linked List — 20/20 programs added
- [x] Doubly Linked List — 12/12 programs added
- [x] Stack and Queue — 11/11 programs added
- [x] Greedy — 6/6 programs added
- [x] 2026 Batch Latest Questions — 7/7 programs added
- [ ] Original PDF upload

## Final coding verification — 30 December 2026

- [x] All 148 C# source files across the 9 topic folders were inspected.
- [x] No unmatched braces, parentheses, or brackets were detected by the source-structure check.
- [x] Every inspected file contains a `Main()` entry point.
- [x] Every inspected file contains standard-input and console-output calls.
- [x] No common unfinished markers such as `TODO`, `NotImplementedException`, or `your code here` were detected.
- [x] All 148 C# source files compiled successfully, one at a time, using the .NET 11 SDK in [GitHub Actions run #24](https://github.com/vivekashyap49/c_hash_blackbook/actions/runs/52670214942). Result: 148 passed, 0 failed.
- [x] All 148 C# source files have at least one end-to-end input/output regression case; all 148 passed in [GitHub Actions run #24](https://github.com/vivekashyap49/c_hash_blackbook/actions/runs/52670214942).
- [x] The final coding verification contains 264 cases: 148 baseline cases plus 116 additional tests. All 264 passed in [GitHub Actions run #24](https://github.com/vivekashyap49/c_hash_blackbook/actions/runs/52670214942).
- [x] Added deterministic brute-force comparison tests, numeric boundary cases and stress tests. Passing a finite set of regression cases is not a complete correctness proof.
- [x] Began algorithm-level review of Maths, Arrays, Strings, Story-Based PYQs, Singly/Doubly Linked Lists, Stack/Queue and Greedy and 2026 latest-question solutions. Fixed Q37 Pascal's Triangle overflow by using `BigInteger`; the change passed the 148-file CI compilation.
- [ ] Original `DSA BLACKBOOK.pdf` upload remains pending. The 2.3 MB source PDF is available in the ChatGPT conversation, but the connected GitHub write route available here does not provide a direct binary-file upload operation.

**Audit scope:** At run #24, all 148 source files compiled and all 264 runtime regression cases passed. Every source file has at least one passing case. The planned coding and verification work is complete; finite tests do not guarantee correctness for every possible input.

## Follow-up correctness improvements

- Corrected duplicate-group pointer crossing in DLL pair search (Q11).
- Used BigInteger in maximum product subarray (Arrays Q47) to avoid Int64 overflow.
- Simplified longest common prefix (Strings Q56) to a character-by-character scan, avoiding repeated substring copies.
- Added 7 focused regression cases; the suite now contains 240 cases. All 240 passed in run #22.

## Additional algorithm review

- Q63 counts only characters required by the target string, using O(k) auxiliary dictionary entries where k is the number of distinct target characters.
- Q40 prints unique triplets as they are found rather than retaining an O(number of triplets) result list.
- Q08 Armstrong number now documents its nested-loop multiplication complexity accurately.
- Added 15 deterministic regression cases, with expected results derived by exhaustive enumeration of triplets, subarrays or substrings. The suite now contains 255 tests. All 255 cases passed in run #23.

## Numeric boundary and stress review

- Latest Questions Q02 now uses BigInteger for the sum and final cost; the GCD of individual positive Int64 prices remains Int64.
- Added 9 tests, including 1,000-element subset counting modulo 1,000,000,007 and a 65,536-character fake-palindrome input whose answer exceeds Int32.
- Total: 264 regression cases. All 264 passed in run #24, with zero failed tests.

## Run regression tests on Windows

The test cases are stored in `tests/RegressionCases.json`. Run them with:

```powershell
Set-ExecutionPolicy -Scope Process -ExecutionPolicy Bypass
.\scripts\Run-Regression-Tests.ps1
```

The script compiles each selected source file, runs its input, compares the output with the expected result, and creates `regression-results.csv`.

## Compile every solution on Windows

A PowerShell verification script is available at `scripts/Verify-All-Solutions.ps1`. It compiles each `.cs` file separately, because every question intentionally has its own `Main()`.

From the repository root in PowerShell:

```powershell
Set-ExecutionPolicy -Scope Process -ExecutionPolicy Bypass
.\scripts\Verify-All-Solutions.ps1
```

The script targets `.NET 11` by default, matching the SDK version previously used for this repository. If a different target framework is installed, pass it explicitly:

```powershell
.\scripts\Verify-All-Solutions.ps1 -TargetFramework net10.0
```

It creates a `verification-results.csv` report in the repository root and removes its temporary build folder after completion. The script performs compilation only; it does not execute programs or validate their sample outputs.
