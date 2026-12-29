# C# DSA Blackbook Solutions

Beginner-friendly, standalone C# console solutions for the questions in the attached DSA Blackbook.

## Folder structure
- 01_Maths/ — 16 questions (completed)
- 02_Arrays/ — 36 questions (completed)
- 03_Strings/ — 12 questions (completed)
- 04_Story_Based_PYQs/
- 05_Singly_Linked_List/
- 06_Doubly_Linked_List/
- 07_Stack_and_Queue/
- 08_Greedy/
- 09_2026_Batch_Latest_Questions/
- DSA BLACKBOOK.pdf — original source PDF (upload pending)

## Run one solution at a time
Every question file has its own Main method. Run only the selected file.

    dotnet run --file 01_Maths/Q01_Count_Digits.cs

Or use the C# compiler:

    csc 01_Maths/Q01_Count_Digits.cs
    Q01_Count_Digits.exe

Do not compile every question file together because each file intentionally has its own entry point.

## Coding conventions
- Input is read from standard input using Console.ReadLine().
- Output is written to standard output. No decorative prompts are printed, keeping solutions suitable for online judges and TCS NQT-style practice.
- Each solution contains comments explaining the logic and complexity.
- Inputs are validated where practical.
- The PDF problem statements and examples are the primary reference. Ambiguous or incomplete statements are documented instead of silently changed.

## Progress
- [x] Maths — 16/16 programs added
- [x] Arrays — 36/36 programs added
- [x] Strings — 12/12 programs added
- [ ] Story-Based PYQs
- [ ] Singly Linked List
- [ ] Doubly Linked List
- [ ] Stack and Queue
- [ ] Greedy
- [ ] 2026 Batch Latest Questions
- [ ] Original PDF upload
