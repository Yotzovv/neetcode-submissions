public class Solution {    
    public bool IsSubtree(TreeNode root, TreeNode subRoot) {
        if (root is null) return false;
        if (IsSameTree(root, subRoot)) return true;
        
        var left = IsSubtree(root.left, subRoot);
        var right = IsSubtree(root.right, subRoot);

        return left || right;
    }

    public bool IsSameTree(TreeNode root, TreeNode subRoot) {
        if (root.val != subRoot.val) return false;

        var queue = new Queue<(TreeNode,TreeNode)>();
        queue.Enqueue((root,subRoot));

        while (queue.Count > 0) {
            var (q,p) = queue.Dequeue();
            if (q is null && p is null) continue;
            if (q is null || p is null) return false;
            if (q.val != p.val) return false;

            queue.Enqueue((q.left,p.left));
            queue.Enqueue((q.right,p.right));
        }

        return true;
    }
}
