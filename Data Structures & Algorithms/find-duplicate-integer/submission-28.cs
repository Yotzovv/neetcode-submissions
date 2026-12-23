public class Solution {
    // Binary search
    public int FindDuplicate(int[] nums) {			// nums=[1,2,3,2,2]
        int low = 1;								// low=2
        int high = nums.Length - 1;					// high=2

        while (low < high) {
            int count = 0;							// count=1
            var mid = low + (high-low) / 2;			// mid=1

            for (int i = 0; i < nums.Length; i++)
                if (nums[i] <= mid) count++;
            
            if (count > mid) high = mid;
            else low = mid + 1;
        }

        return low;
    }
}
