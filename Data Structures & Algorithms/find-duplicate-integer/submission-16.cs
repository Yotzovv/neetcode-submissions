public class Solution {
    public int FindDuplicate(int[] nums) {		    // nums=[1,3,4,2,2]
        foreach (var n in nums) {				    // n=3
            var idx = Math.Abs(n) - 1;			    // idx=2

            if (nums[idx] > 0) nums[idx] = -nums[idx];
            else return Math.Abs(n);
        }

        return -1;
    }
}