public class Solution {
    public int FindDuplicate(int[] nums) {
        // Bit manipulation
        var res = 0;

        for (int bit = 0; bit <= 31; bit++) {
        	int x = 0, y = 0;
            var mask = 1 << bit;

            foreach(var num in nums)
                if ((num & mask) != 0) x++;
        
            for (int i = 0; i < nums.Length; i++)
                if ((i & mask) != 0) y++;

            if (x > y) res |= mask;
        }

	    return res;
    }
}