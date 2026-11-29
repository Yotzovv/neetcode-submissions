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
    public bool HasCycle(ListNode head)
    {
        var visited = new HashSet<ListNode>();
        var curr = head;

        while (curr is not null)
        {
            if (!visited.Add(curr)) return true;
            curr = curr.next;
        }

        return false;
    }
}
