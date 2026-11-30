/**
 * Definition for singly-linked list.
 * public class ListNode {
 *     public int val;
 *     public ListNode next;
 *     public ListNode(int val=0, ListNode next=null) {
 *         this.val = val;
 *         this.next = next;
 *     }
 * }
 */

public class Solution {
    public ListNode ReorderList(ListNode head)
    {
        if (head?.next is null) return head;

        var mid = GetMidNodes(head);
        var right = ReverseNode(mid);
        mid.next = null;
        
        return Merge(head, right);
    }

    private ListNode? Merge(ListNode? left, ListNode? right)
    {
        ListNode? head = left;

        while (left is not null && right is not null)
        {
            var leftNext = left.next;
            var rightNext = right.next; //6

            left.next = right;  // 2->8
            right.next = leftNext;
            
            left = leftNext;
            right = rightNext;
        }
            
        return head;
    }

    private ListNode? GetMidNodes(ListNode head)
    {
        var slow = head;
        var fast = head.next;

        while (fast?.next is not null)
        {
            slow = slow.next!;
            fast = fast.next?.next;
        }
        
        return slow;
    }

    private ListNode? ReverseNode(ListNode? head)
    {
        ListNode? prev = null;
        var curr = head;
        
        while (curr is not null)
        {
            var next = curr.next;
            curr.next = prev;

            prev = curr;
            curr = next;
        }

        return prev;
    }
}
