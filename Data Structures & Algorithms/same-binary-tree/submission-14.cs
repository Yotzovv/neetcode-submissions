// Iterative DFS
public class Solution {
    public bool IsSameTree(TreeNode p, TreeNode q) {
        var stack = new Stack<(TreeNode, TreeNode)>();
        stack.Push((p,q));

        while (stack.Count > 0) {
            var (pn, qn) = stack.Pop();
            if (pn is null && qn is null) continue;
            if (pn is null || qn is null) return false;
            if (pn.val != qn.val) return false;

            stack.Push((pn.left,qn.left));
            stack.Push((pn.right,qn.right));
        }

        return true;
    }
}
