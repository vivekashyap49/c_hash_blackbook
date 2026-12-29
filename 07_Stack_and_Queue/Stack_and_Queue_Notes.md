# Stack and Queue — C# Study Notes

## 1. What is a Stack?

A stack is a linear data structure that follows **LIFO**: Last In, First Out.

The last item inserted is the first item removed.

Example:

```text
Push 10
Push 20
Push 30

Top -> 30
       20
       10

Pop returns 30.
```

Important operations:
- `Push(x)`: insert x at the top.
- `Pop()`: remove and return the top item.
- `Peek()` / `Top()`: read the top item without removing it.
- `Count`: number of stored items.

## 2. What is a Queue?

A queue follows **FIFO**: First In, First Out.

The first item inserted is the first item removed.

Example:

```text
Front -> 10  20  30 <- Rear

Dequeue returns 10.
```

Important operations:
- `Enqueue(x)`: insert x at the rear.
- `Dequeue()`: remove and return the front item.
- `Peek()` / `Front()`: read the front item without removing it.

## 3. Stack and Queue in C#

C# provides built-in generic collections:

```csharp
using System.Collections.Generic;

Stack<int> stack = new Stack<int>();
stack.Push(10);
stack.Push(20);

Console.WriteLine(stack.Peek()); // 20
Console.WriteLine(stack.Pop());  // 20

Queue<int> queue = new Queue<int>();
queue.Enqueue(10);
queue.Enqueue(20);

Console.WriteLine(queue.Peek());    // 10
Console.WriteLine(queue.Dequeue()); // 10
```

Use `Count` before calling `Pop`, `Peek`, or `Dequeue` if the collection may be empty.

## 4. Implement Stack Using an Array — IMPORTANT

Maintain an integer variable called `top`.

- Initially, `top = -1`.
- Push: increment top and store the value.
- Pop: read the top value and decrement top.
- Peek: read the value at top without changing it.
- Overflow: `top == capacity - 1`.
- Underflow: `top == -1`.

```csharp
int[] stack = new int[5];
int top = -1;

// Push
stack[++top] = 10;

// Peek
int value = stack[top];

// Pop
int removed = stack[top--];
```

The example assumes there is enough capacity and the stack is not empty. Always check overflow and underflow in a complete program.

Time: Push O(1), Pop O(1), Peek O(1).

## 5. Implement Queue Using an Array

A simple array queue can waste space after several dequeue operations because the front index keeps moving.

A **circular queue** solves this by wrapping the indexes around.

Important variables:
- `front`: index of the first element.
- `rear`: index of the last element.
- `count`: number of stored elements.

Next rear position:

```csharp
rear = (rear + 1) % capacity;
```

Next front position:

```csharp
front = (front + 1) % capacity;
```

Always check whether the queue is full or empty before using the modulo operation. A zero-capacity queue cannot accept an element.

Time: Enqueue O(1), Dequeue O(1), Front O(1).

## 6. Valid Parentheses — IMPORTANT (Blackbook)

A bracket string is valid when:
1. Every opening bracket has a matching closing bracket.
2. Brackets close in the correct order.
3. No closing bracket appears without its matching opening bracket.

Use a stack:
1. Push every opening bracket.
2. For a closing bracket, check the stack is not empty.
3. Pop and verify that the types match.
4. At the end, the stack must be empty.

Example:

```text
Input:  {[()]}
Output: true

Input:  {[(])}
Output: false
```

Time: O(n). Extra Space: O(n).

## 7. Next Greater Element — IMPORTANT (Blackbook)

For every array element, find the first element to its right that is strictly greater.

Example:

```text
Array:  4  5  2  10
Answer: 5 10 10 -1
```

Use a monotonic decreasing stack of indexes:
1. Traverse from left to right.
2. While the current value is greater than the value at the stack's top index, the current value is the answer for that earlier index.
3. Push the current index.
4. Unresolved positions remain -1.

Each index enters and leaves the stack at most once.

Time: O(n). Extra Space: O(n).

Important: This solution finds the next greater value to the right in a normal array. A circular next-greater problem needs a different traversal.

## 8. Asteroid Collision — IMPORTANT (Blackbook)

- Positive asteroid: moves right.
- Negative asteroid: moves left.
- Two asteroids collide only when a right-moving asteroid is before a left-moving asteroid.

For a possible collision:
- Smaller asteroid is destroyed.
- Larger asteroid survives.
- Equal sizes destroy both.

Use a stack of surviving asteroids:
1. Process asteroids from left to right.
2. A collision is possible only when the current asteroid is negative and the stack top is positive.
3. Compare their magnitudes.
4. Continue while the current asteroid may collide with earlier survivors.
5. Push the current asteroid only if it survives.

Example:

```text
Input:  5 10 -5
Output: 5 10
```

Time: O(n). Extra Space: O(n).

## 9. Trapping Rainwater — IMPORTANT (Blackbook)

Water above a bar depends on:
- Maximum height to its left.
- Maximum height to its right.
- Current bar height.

For index i:

```text
waterAtI = min(leftMax, rightMax) - height[i]
```

A two-pointer method uses O(1) extra space:
1. Start one pointer at each end.
2. Maintain `leftMax` and `rightMax`.
3. Process the side with the smaller current boundary.
4. Add trapped water when the current height is below that side's maximum.

Example:

```text
Heights: 4 2 0 3 2 5
Water:   0 2 4 1 2 0
Total:   9
```

Time: O(n). Extra Space: O(1), excluding the input array.

## 10. Queue Using Two Stacks

Use two stacks:
- `incoming`: new values are pushed here.
- `outgoing`: values are popped from here.

When dequeue is requested:
1. If outgoing is not empty, pop from it.
2. If outgoing is empty, move every item from incoming to outgoing.
3. Pop the top of outgoing.

Only transfer when outgoing is empty. Otherwise, the queue order would be broken.

Enqueue: O(1). Dequeue: amortized O(1), because each item moves between stacks at most once.

## 11. Min Stack

A Min Stack supports normal stack operations and returns the minimum value in O(1).

Maintain:
- One stack for all values.
- One auxiliary stack for minimum values.

When pushing x, push it to the minimum stack if:
- The minimum stack is empty, or
- x is less than or equal to its current top.

When popping x, also pop the minimum stack if x equals its top.

Use `<=`, not only `<`, so duplicate minimum values are handled correctly.

Time: Push O(1), Pop O(1), Top O(1), GetMin O(1).

## 12. Stock Span Problem

The stock span for a day is the number of consecutive days ending on that day for which the price was less than or equal to today's price.

Example:

```text
Prices: 100 80 60 70 60 75 85
Span:     1  1  1  2  1  4  6
```

Use a stack of indexes with decreasing prices:
1. Remove previous indexes whose prices are less than or equal to today's price.
2. If the stack is empty, span is i + 1.
3. Otherwise, span is i - stackTop.
4. Push today's index.

Time: O(n). Extra Space: O(n).

## 13. Next Smaller Element

This is similar to Next Greater Element:
- Find the first strictly smaller value to the right.
- Keep unresolved indexes in a stack.
- When a smaller value arrives, it resolves larger values waiting on the stack.
- Unresolved elements receive -1.

Time: O(n). Extra Space: O(n).

## 14. Stack Using Two Queues

The implementation in this folder makes PUSH expensive:
1. Enqueue the new value into the helper queue.
2. Move every old value from the main queue behind it.
3. Swap the queue references.

The newest value is always at the front of the main queue.

Push: O(n). Pop: O(1). Top: O(1).

An alternative design makes PUSH O(1) and POP O(n).

## 15. Common mistakes to avoid

- Confusing LIFO with FIFO.
- Calling Pop/Peek/Dequeue on an empty collection.
- Forgetting overflow in a fixed-size array stack or queue.
- Forgetting circular wrap-around in a circular queue.
- Using `>=` instead of `>` when the problem asks for a strictly greater element.
- Treating equal asteroids as if one survives; both are destroyed.
- Assuming asteroids moving in the same direction collide.
- Using nested loops for Next Greater Element when a monotonic stack gives O(n).
- Forgetting duplicate minimum values in Min Stack.
- Confusing a normal next-greater problem with the circular version.

## 16. Complexity quick revision

| Problem / operation | Time | Extra Space |
|---|---:|---:|
| Valid Parentheses | O(n) | O(n) |
| Next Greater Element | O(n) | O(n) |
| Asteroid Collision | O(n) | O(n) |
| Trapping Rainwater (two pointers) | O(n) | O(1) |
| Stack Push / Pop / Peek | O(1) | O(1) per operation |
| Circular Queue Enqueue / Dequeue | O(1) | O(1) per operation |
| Queue using two stacks | Amortized O(1) | O(n) |
| Min Stack operations | O(1) | O(n) |
| Stock Span | O(n) | O(n) |
| Next Smaller Element | O(n) | O(n) |
| Stack using two queues | Push O(n), Pop O(1) | O(n) |
