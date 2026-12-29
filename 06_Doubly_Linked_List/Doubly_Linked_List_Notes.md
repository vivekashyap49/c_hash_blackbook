# Doubly Linked List — C# Study Notes

## 1. What is a doubly linked list?

A doubly linked list (DLL) is a linear data structure made of nodes. Each node stores:
- `Data`: the value.
- `Prev`: reference to the previous node.
- `Next`: reference to the next node.

A normal DLL has:
- Head: first node; `head.Prev == null`.
- Tail: last node; `tail.Next == null`.

Visual structure:

```text
NULL <- [10] <-> [20] <-> [30] -> NULL
         Head              Tail
```

## 2. Node class in C#

```csharp
class Node
{
    public int Data;
    public Node Prev;
    public Node Next;

    public Node(int data)
    {
        Data = data;
        Prev = null;
        Next = null;
    }
}
```

The `Prev` and `Next` fields store references to other node objects.

## 3. Singly vs doubly linked list

| Feature | Singly linked list | Doubly linked list |
|---|---|---|
| Node references | Next | Prev and Next |
| Forward traversal | Yes | Yes |
| Backward traversal | No | Yes |
| Delete a known node with its reference | Usually need previous node | Can unlink using Prev and Next |
| Memory per node | Lower | Higher |
| Pointer updates | Fewer | More; both links must stay correct |

A DLL is not automatically faster for every operation. It uses extra memory and requires more careful pointer maintenance.

## 4. The most important DLL invariant

If A is immediately before B, both references must agree:

```csharp
A.Next == B
B.Prev == A
```

Always check both directions after insertion or deletion.

Also:
- `head.Prev` must be null.
- `tail.Next` must be null.

## 5. Create a DLL

Maintain both head and tail while appending nodes.

```csharp
Node head = null;
Node tail = null;

Node node = new Node(value);
node.Prev = tail;

if (head == null)
    head = node;
else
    tail.Next = node;

tail = node;
```

This takes O(1) per insertion when tail is maintained, so creating a list of n nodes takes O(n).

## 6. Traverse in both directions

### Forward

```csharp
Node current = head;

while (current != null)
{
    Console.WriteLine(current.Data);
    current = current.Next;
}
```

### Backward

```csharp
Node current = tail;

while (current != null)
{
    Console.WriteLine(current.Data);
    current = current.Prev;
}
```

Use a separate `current` variable. Do not move head or tail when you still need those references.

## 7. Insert at head — IMPORTANT

```csharp
Node newNode = new Node(value);
newNode.Next = head;

if (head != null)
    head.Prev = newNode;

head = newNode;
```

Remember the empty-list case: when head is null, the new node becomes both head and tail.

## 8. Insert at tail

When tail is available:

```csharp
Node newNode = new Node(value);
newNode.Prev = tail;

if (tail != null)
    tail.Next = newNode;
else
    head = newNode;

tail = newNode;
```

This is O(1) after the list has been built.

## 9. Insert at Kth position — IMPORTANT

Use 1-based positions:
- K = 1: insert before head.
- K = n + 1: insert after tail.
- Otherwise, find the node currently at position K and link the new node before it.

When inserting newNode between previousNode and nextNode:

```csharp
newNode.Prev = previousNode;
newNode.Next = nextNode;

previousNode.Next = newNode;

if (nextNode != null)
    nextNode.Prev = newNode;
```

Check the boundary cases before dereferencing a node.

## 10. Delete head and tail — IMPORTANT

### Delete head

```csharp
if (head != null)
{
    head = head.Next;

    if (head != null)
        head.Prev = null;
    else
        tail = null;
}
```

### Delete tail

```csharp
if (tail != null)
{
    tail = tail.Prev;

    if (tail != null)
        tail.Next = null;
    else
        head = null;
}
```

A DLL can delete its tail in O(1) if a tail reference is maintained.

## 11. Delete a known node

If current points to the node to delete:

```csharp
if (current.Prev != null)
    current.Prev.Next = current.Next;
else
    head = current.Next;

if (current.Next != null)
    current.Next.Prev = current.Prev;
else
    tail = current.Prev;
```

The unlink operation is O(1) once current is known. Searching for a value still takes O(n).

## 12. Reverse a DLL — IMPORTANT

At every node, swap the roles of Prev and Next. Save the original Next before changing the links.

```csharp
Node current = head;
Node newHead = null;

while (current != null)
{
    Node originalNext = current.Next;

    current.Next = current.Prev;
    current.Prev = originalNext;

    newHead = current;
    current = originalNext;
}

head = newHead;
```

Complexity: O(n) time and O(1) extra space.

## 13. Find pairs with a given sum in a sorted DLL

This uses the two-pointer technique:
- left starts at head.
- right starts at tail.
- If left.Data + right.Data equals target, record the pair and move both.
- If the sum is smaller, move left forward.
- If the sum is larger, move right backward.

Because the list is sorted, the pointers move toward one another without needing nested loops.

Complexity: O(n) time. Output storage depends on the number of pairs.

## 14. Remove duplicates from a sorted DLL

Compare each node with its next node:
- If values differ, move forward.
- If values are equal, bypass the next node.
- Repair the backward reference of the node after the removed node.

```csharp
if (current.Data == current.Next.Data)
{
    Node duplicate = current.Next;
    current.Next = duplicate.Next;

    if (duplicate.Next != null)
        duplicate.Next.Prev = current;
}
else
{
    current = current.Next;
}
```

Complexity: O(n) time and O(1) extra space.

## 15. Common mistakes to avoid

- Updating `Next` but forgetting to update `Prev`.
- Updating `Prev` but forgetting to update `Next`.
- Forgetting that head.Prev must be null.
- Forgetting that tail.Next must be null.
- Not handling the empty-list case.
- Not handling the one-node list when deleting head or tail.
- Accidentally replacing the tail when the task says “insert before tail”.
- Using a 0-based index when the question expects a 1-based position.
- Moving the head pointer during traversal instead of using a temporary current pointer.
- Changing links before saving the original next node while reversing.

## 16. Complexity quick revision

| Operation | Time complexity |
|---|---:|
| Traverse forward/backward | O(n) |
| Search by value | O(n) |
| Insert at head | O(1) |
| Insert at tail with tail reference | O(1) |
| Delete head | O(1) |
| Delete tail with tail reference | O(1) |
| Insert/delete after locating a node | O(1) |
| Insert/delete at Kth position | O(n) |
| Reverse DLL | O(n) |
| Find pairs in sorted DLL | O(n) |
| Remove duplicates from sorted DLL | O(n) |

Remember: O(1) pointer changes do not mean the whole operation is O(1) if you first have to search for the position or value.
