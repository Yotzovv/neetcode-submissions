public class Solution {
    public Node copyRandomList(Node head) {
        var oldToCopy = new Dictionary<Node,Node>();

        var dummy = head;
        while (dummy != null)
        {
            var copy = new Node(dummy.val);
            oldToCopy[dummy] = copy;
            dummy = dummy.next;
        }

        dummy = head;
        while (dummy != null)
        {
            var copy = oldToCopy[dummy];
            copy.next = dummy.next != null ? oldToCopy[dummy.next] : null;
            copy.random = dummy.random != null ? oldToCopy[dummy.random] : null;

            dummy = dummy.next;
        }
        

        return head != null ? oldToCopy[head] : null;
    }
}
