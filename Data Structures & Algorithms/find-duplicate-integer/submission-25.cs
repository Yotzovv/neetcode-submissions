public class Solution {
    public int FindDuplicate(int[] nums) {
        Array.Sort(nums);
        for (int i = 0; i < nums.Length; i++) {
            var found = Array.BinarySearch(nums, i+1, nums.Length-i-1, nums[i]);
            if (found >= 0) return nums[i];
        }

	    return -1;
    }
}
