public class Solution {
    public bool IsSameTree(TreeNode p, TreeNode q) {
        if (p is null && q is null) return true;
        if (p is null || q is null) return false;
        if (p.val != q.val) return false;

        var left = IsSameTree(p.left, q.left);
        var right = IsSameTree(p.right, q.right);

        return left && right;
    }
}

/*
——— p=[1,2,3], q=[1,2,3] ----------
p  q  left  right  status
4a 4b true  true   returns true
2a 2b true  true   returns true
5a 5b true  true   returns true
3a 3b true  true   returns true
1a 1b true  true   returns true
*/
