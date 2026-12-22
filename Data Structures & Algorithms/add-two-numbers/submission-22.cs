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
    public ListNode AddTwoNumbers(ListNode l1, ListNode l2) {
		var carry = 0;	
		var digit = 0;
		var node = new ListNode();
		var head = node;

		while (l1 != null || l2 != null || carry > 0) {			// [1,4],[2,5],[3,6]
			var l1_val = l1?.val ?? 0;
			var l2_val = l2?.val ?? 0;

			var sum = l1_val + l2_val + carry;				// sum=9
			carry = sum > 9 || 0 < sum ? sum / 10 : 0;		// new_carry=0
			digit = sum % 10;							    // digit=9

			node.next = new ListNode(digit);			    // n1=5, n2=7, n3=9
			
			if ((l1,l2,l1?.next,l2?.next) is (null,null,null,null) && carry > 0) continue;

			l1 = l1?.next;
			l2 = l2?.next;
			node = node.next;
		}
		
		return head.next;								// 5->7->9
	}
}
