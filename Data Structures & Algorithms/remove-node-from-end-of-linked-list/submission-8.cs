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
    public ListNode RemoveNthFromEnd(ListNode head, int n) {
        var nodesCount = 0;
        var tmp = head;
        while (tmp != null)
        {
            nodesCount++;
            tmp = tmp.next;
        }

        var removeIndex = nodesCount - n - 1;
        if (removeIndex < 0) return head.next;

        tmp = head;
        while (removeIndex != 0)
        {
            removeIndex--;
            tmp = tmp.next;
        }

        tmp.next = tmp.next.next;

        return head;
    }
}
