/**
 * Definition for a binary tree node.
 * public class TreeNode {
 *     public int val;
 *     public TreeNode left;
 *     public TreeNode right;
 *     public TreeNode(int val=0, TreeNode left=null, TreeNode right=null) {
 *         this.val = val;
 *         this.left = left;
 *         this.right = right;
 *     }
 * }
 */

public class Solution {
    public int MaxDepth(TreeNode root) {
        if (root == null) return 0;

        var stack = new Stack<Tuple<TreeNode, int>>();
        stack.Push(new Tuple<TreeNode, int>(root, 1));

        var max_depth = 0;

        while (stack.Count > 0) {
            var current = stack.Pop();
            var node = current.Item1;
            var depth = current.Item2;

            max_depth = Math.Max(max_depth, depth);

            if (node.left is not null) stack.Push(new Tuple<TreeNode, int>(node.left, depth+1));
            if (node.right is not null) stack.Push(new Tuple<TreeNode, int>(node.right, depth+1));
        }

        return max_depth;
    }
}
