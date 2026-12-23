public class Solution {
    public int FindDuplicate(int[] nums) {
        var seen = new int[nums.Length];		// seen= [0,0,0,0,0]

        for (int i = 0; i < nums.Length; i++) {
            if (seen[nums[i]-1] > 0) return nums[i];
            seen[nums[i]-1]=nums[i];
        }

        return -1;
    }
}
