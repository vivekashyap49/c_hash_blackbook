# Singly Linked List — Study Notes (C#)

## 1. What is a linked list?

A linked list is a linear data structure made of nodes. Each node stores:
- Data: the value.
- Next: a reference to the next node.

Unlike an array, linked-list nodes do not need to occupy adjacent memory locations. The list is accessed through its first node, called the **head**.

A normal singly linked list ends when the last node's `Next` is `null`.

## 2. Node class in C#

```csharp
class Node
{
    public int Data;
    public Node Next;

    public Node(int data)
    {
        Data = data;
        Next = null;
    }
}
```

- `head` stores the reference to the first node.
- `tail` can optionally store the last node.
- `Next` connects one node to the next node.
- A node is an object; assigning one node variable to another copies the reference, not the whole node.

## 3. Array vs singly linked list

| Operation | Array | Singly linked list |
|---|---:|---:|
| Access by index | O(1) | O(n) |
| Search by value | O(n) | O(n) |
| Insert at beginning | O(n) due to shifting | O(1) |
| Delete at beginning | O(n) due to shifting | O(1) |
| Insert after a known node | O(n) due to shifting | O(1) |
| Delete after a known previous node | O(n) due to shifting | O(1) |
| Traverse all nodes | O(n) | O(n) |

Important: inserting at the tail of a singly linked list is O(1) only when a tail reference is maintained. Without it, we must traverse from head and it takes O(n).

## 4. Traversal

Start at head and follow Next until null.

```csharp
Node current = head;

while (current != null)
{
    Console.WriteLine(current.Data);
    current = current.Next;
}
```

Never move the head reference itself when you still need to retain the start of the list. Use a separate `current` variable.

## 5. Insertion

### Insert at head

```csharp
Node newNode = new Node(value);
newNode.Next = head;
head = newNode;
```

Order matters: connect the new node to the old head before updating head.

### Insert at tail

If a tail reference is available:

```csharp
Node newNode = new Node(value);

if (head == null)
    head = newNode;
else
    tail.Next = newNode;

tail = newNode;
```

### Insert at position K (1-based)

- If K = 1, insert at head.
- Otherwise, move to node K-1.
- Point newNode.Next to current.Next.
- Point current.Next to newNode.

The new node must be connected to the remaining list before the previous link is changed.

## 6. Deletion

### Delete head

```csharp
if (head != null)
    head = head.Next;
```

### Delete tail

- Empty list: nothing to delete.
- One node: set head to null.
- More than one node: find the node before tail and set its Next to null.

A singly linked list cannot move backward from tail, so deleting the tail takes O(n).

### Delete Kth node

For K = 1, move head to head.Next. Otherwise, move to K-1 and bypass the target node:

```csharp
current.Next = current.Next.Next;
```

Validate K before accessing nodes.

## 7. Reverse a linked list — IMPORTANT

Use three references:
- previous
- current
- nextNode

```csharp
Node previous = null;
Node current = head;

while (current != null)
{
    Node nextNode = current.Next;
    current.Next = previous;
    previous = current;
    current = nextNode;
}

head = previous;
```

Why save nextNode first? If current.Next is reversed before saving the original next node, the remaining list becomes unreachable.

Complexity: O(n) time and O(1) extra space.

## 8. Find the middle — IMPORTANT

Use slow and fast pointers:
- slow moves one node.
- fast moves two nodes.

```csharp
Node slow = head;
Node fast = head;

while (fast != null && fast.Next != null)
{
    slow = slow.Next;
    fast = fast.Next.Next;
}
```

When fast reaches the end, slow is at the middle. With this loop condition, an even-sized list returns its second middle.

Complexity: O(n) time and O(1) extra space.

## 9. Palindrome linked list — IMPORTANT

A list is a palindrome if it reads the same forward and backward.

Efficient approach:
1. Find the middle with slow and fast pointers.
2. Skip the middle node if the length is odd.
3. Reverse the second half.
4. Compare the first and second halves.
5. Restore the second half if the original list must remain unchanged.

Complexity: O(n) time and O(1) extra space.

## 10. Intersection of two linked lists — IMPORTANT

Two lists intersect only if they share the same node object from some point onward. Having equal values is not enough.

Two-pointer approach:
- Pointer A traverses list A, then list B.
- Pointer B traverses list B, then list A.
- If an intersection exists, they meet at the shared node.
- If no intersection exists, both eventually become null.

Complexity: O(n + m) time and O(1) extra space.

## 11. Detect a cycle — IMPORTANT (Floyd's algorithm)

A cycle exists when following Next eventually brings us back to a node already visited.

Use slow and fast pointers:
- slow moves one step.
- fast moves two steps.
- If they meet, a cycle exists.
- If fast or fast.Next becomes null, no cycle exists.

Complexity: O(n) time and O(1) extra space.

### Find cycle entry

After slow and fast meet:
1. Move slow back to head.
2. Keep fast at the meeting point.
3. Move both one step at a time.
4. Their next meeting point is the cycle entry.

### Find cycle length

After the pointers meet:
1. Keep one pointer at the meeting node.
2. Move another pointer around the cycle.
3. Count steps until it returns to the meeting node.

## 12. Kth node from the end

Use two pointers:
1. Move fast K steps forward.
2. Move slow and fast together until fast reaches null.
3. Slow now points to the Kth node from the end.

Validate that K is positive and does not exceed the list length.

Complexity: O(n) time and O(1) extra space.

## 13. Common mistakes to avoid

- Forgetting the empty-list case.
- Losing the head reference while traversing.
- Updating links in the wrong order during insertion.
- Forgetting the one-node case while deleting the tail.
- Accessing `current.Next.Next` without checking that `current.Next` exists.
- Confusing a 0-based array index with a 1-based linked-list position.
- Comparing node values instead of node references for intersection.
- Trying to print or traverse a cyclic list without first handling the cycle.
- Forgetting to restore the second half after a palindrome check.
- Forgetting to update head after reversing the list.

## 14. Complexity quick revision

| Problem | Time | Algorithm extra space |
|---|---:|---:|
| Traversal | O(n) | O(1) |
| Insert at head | O(1) | O(1) |
| Insert at tail without tail reference | O(n) | O(1) |
| Delete head | O(1) | O(1) |
| Delete tail | O(n) | O(1) |
| Reverse | O(n) | O(1) |
| Find middle | O(n) | O(1) |
| Palindrome check | O(n) | O(1) |
| Intersection | O(n + m) | O(1) |
| Cycle detection | O(n) | O(1) |
| Kth from end | O(n) | O(1) |

The standalone practice programs also allocate memory for their input nodes; the table's space column refers to the algorithm's additional working memory.
