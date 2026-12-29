public class Solution {
    public int DiameterOfBinaryTree(TreeNode root) {
        var postOrder = new Stack<TreeNode>();
        var stack = new Stack<TreeNode>();
        stack.Push(root);

        while (stack.Count > 0) {
            var curr = stack.Pop();
            if (curr.left is not null) stack.Push(curr.left);
            if (curr.right is not null) stack.Push(curr.right);
            postOrder.Push(curr);
        }

	    var heights = new Stack<int>();
        var diameter = 0;
        while (postOrder.Count > 0) {
            var node = postOrder.Pop();
            var left = node.left is null ? 0 : heights.Pop();
	     	var right = node.right is null ? 0 : heights.Pop();
		
		    diameter = Math.Max(diameter, left + right);
		    heights.Push(1 + Math.Max(left, right));
        }

        return diameter;
    }
}
