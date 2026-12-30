public class Solution {
    public bool IsBalanced(TreeNode root) {
        var isBalanced = DFS(root)[0] == 1;
        return isBalanced;
    }

    public int[] DFS(TreeNode node) {
        if (node is null) return new int[] { 1,0 };
        
        int[] left = DFS(node.left);
        int[] right = DFS(node.right);

        var isBalanced = (left[0] == 1 && right[0] == 1)
            && Math.Abs(left[1] - right[1]) <= 1;

        var height = 1 + Math.Max(left[1], right[1]);

        return new int[] { isBalanced ? 1 : 0, height };
    }
}

/*    node    left    right   isBalanced  height        status
      1       [1,1]   [1,2]   true        3             returns [1,3]
      3       [1,1]   [1,0]   true        2             returns [1,2]
      4       [1,0]   [1,0]   true        1             returns [1,1]
      3       -       -                                 waiting left
      1       [1,1]   -                                 waiting right
      2       [1,0]   [1,0]   true        1             returns [1,1]
      1       -                                         waiting left
      ---- exit ----
      IsBalanced: true
*/
