//Given the head of a linked list and an integer val,
//remove all the nodes of the linked list that has Node.val == val, and return the new head.
//Input: head = [1,2,6,3,4,5,6], val = 6 Output: [1,2,3,4,5]
//Example 2: Input: head = [], val = 1 Output: []
//Example 3: Input: head = [7,7,7,7], val = 7 Output: []


using System;
using System.Collections.Generic;

public class ListNode
{
    public int val;
    public ListNode next;
    public ListNode(int val = 0, ListNode next = null)
    {
        this.val = val;
        this.next = next;
    }
}

public class Solution
{
    public static ListNode RemoveElements(ListNode head, int val)
    {
        ListNode dummy = new ListNode(0, head);
        ListNode curr = dummy;

        while (curr.next != null)
        {
            if (curr.next.val == val)
                curr.next = curr.next.next;
            else
                curr = curr.next;
        }
        return dummy.next;
    }

    public static ListNode BuildLinkedList(int[] values)
    {
        if (values.Length == 0) return null;
        ListNode head = new ListNode(values[0]);
        ListNode curr = head;

        for (int i = 1; i < values.Length; i++)
        {
            curr.next = new ListNode(values[i]);
            curr = curr.next;
        }
        return head;
    }

    public static void PrintLinkedList(ListNode head)
    {
        while (head != null)
        {
            Console.Write(head.val);
            if (head.next != null) Console.Write(" -> ");
            head = head.next;
        }
        Console.WriteLine();
    }

    public static void Main()
    {
        Console.Write("Enter list elements (space-separated): ");
        string[] input = Console.ReadLine().Split(' ');
        int[] nums = Array.ConvertAll(input, int.Parse);

        Console.Write("Enter value to remove: ");
        int val = int.Parse(Console.ReadLine());

        ListNode head = BuildLinkedList(nums);

        Console.WriteLine("\nOriginal list:");
        PrintLinkedList(head);

        head = RemoveElements(head, val);

        Console.WriteLine("\nUpdated list:");
        PrintLinkedList(head);
    }
}
