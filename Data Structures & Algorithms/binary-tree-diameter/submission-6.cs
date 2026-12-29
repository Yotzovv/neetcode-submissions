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
    public int DiameterOfBinaryTree(TreeNode root) {
     	int diameter = 0;
        FindDiameter(root, ref diameter);

        return diameter;		// diameter=3
    }

    public int FindDiameter(TreeNode node, ref int diameter) { 
	    if (node is null) return 0;

        var left_length = 1;
        var right_length = 1;

        left_length = FindDiameter(node.left, ref diameter);
        right_length = FindDiameter(node.right, ref diameter);

	    diameter = Math.Max(left_length + right_length, diameter);

        return 1 + Math.Max(left_length, right_length);
    }
}
