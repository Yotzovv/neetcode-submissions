public class Solution {
    public int FindDuplicate(int[] nums) {
        Array.Sort(nums);						// nums=[1,2,2,2,3]

        for (int i = 1; i < nums.Length; i++) {
            if (nums[i] == nums[i-1]) return nums[i];
        }

        return -1;
    }
}
