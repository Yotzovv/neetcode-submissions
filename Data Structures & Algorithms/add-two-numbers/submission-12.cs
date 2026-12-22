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
		var res = SumRec(l1,l2);	// 8->1->8->1->8->1->8->1->9->9->9
		return res;
	}

	public ListNode SumRec(ListNode? l1, ListNode? l2, int carry = 0) { // [9,9],[9,9,1],[9,9,1],[9,9,1],[9,null,1],[9,null,1],[9,null,1],[null,null,1]
		if (l1 == null && l2 == null && carry == 0) return null;

		var l1_val = l1?.val ?? 0;
		var l2_val = l2?.val ?? 0;
		var sum = l1_val + l2_val + carry;							// sum=1
		
		carry = sum > 9 || sum < 0 ? sum / 10 : 0;					// carry=0
		var digit = sum % 10;										// digit=1

		var node = new ListNode(digit);								// n1=8,n2=9,n3=9,n4=9,n5=0,n6=0,n7=0,n8=1
		node.next = SumRec(l1?.next, l2?.next, carry);
		
		return node;
	}
}
