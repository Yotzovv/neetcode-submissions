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
        var maxDepth = RecDFS(root);
        return maxDepth;
    }

    public int RecDFS(TreeNode root) {
        if (root == null) return 0;
        
        var left_depth = 1;
        var right_depth = 1;
        
        if (root.left != null) {
            left_depth += RecDFS(root.left);
        }

        if (root.right != null) {
            right_depth += RecDFS(root.right);
        }

        return Math.Max(left_depth, right_depth);
    }
}
