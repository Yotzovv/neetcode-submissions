public class Solution {
    public bool IsBalanced(TreeNode root) {
        if (root is null) return true;

        var stack = new Stack<TreeNode>();
        var postOrder = new Stack<TreeNode>();
        stack.Push(root);

        while (stack.TryPop(out var node)) {
            if (node is null) continue;
            stack.Push(node.left);
            stack.Push(node.right);
            postOrder.Push(node);
        }
        
        var isBalanced = true;
        var heights = new Stack<int>();

        while (postOrder.TryPop(out var node) && isBalanced) {
            var left = node.left is null ? 0 : heights.Pop();
            var right = node.right is null ? 0 : heights.Pop();
            heights.Push(1 + Math.Max(left, right));

            isBalanced = Math.Abs(left - right) <= 1;
        }

        return isBalanced;
    }
}
