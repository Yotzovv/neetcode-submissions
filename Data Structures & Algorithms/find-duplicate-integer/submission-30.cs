public class Solution {
    public int FindDuplicate(int[] nums) {			// nums=[1,3,4,2,2]
        // Fast & Slow pointers
        int slow = 0;
        int fast = 0;

        while (true) {
            slow = nums[slow];						// slow=4
            fast = nums[nums[fast]];				// fast=4

            if (slow == fast) break;
        }

        var slow2 = 0;							    // slow2=0
        
        while (true) {
            slow = nums[slow];					    // slow=2
            slow2 = nums[slow2];					// slow2=2

            if (slow == slow2) return slow;
        }

        return -1;
    }
}