// Breadth first search
public class Solution {
    public bool IsSameTree(TreeNode p, TreeNode q) {
        var queue = new Queue<(TreeNode, TreeNode)>();
        queue.Enqueue((p,q));

        while (queue.Count > 0) {
            var (qn,pn) = queue.Dequeue();
            if (qn is null && pn is null) continue;
            if (qn is null || pn is null) return false;
            if (qn.val != pn.val) return false;

            queue.Enqueue((qn.left, pn.left));
            queue.Enqueue((qn.right, pn.right));
        }

        return true;
    }
}
