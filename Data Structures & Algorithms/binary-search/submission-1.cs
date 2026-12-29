public class Solution {
    public int Search(int[] nums, int target) {
        int lower = 0;
        int higher = nums.Length - 1;

        while (lower <= higher)
        {
            int mid = (lower + higher) / 2;

            if (nums[mid] < target)
            {
                lower = mid + 1;
            }
            else if (nums[mid] > target)
            {
                higher = mid - 1;
            }
            else
            {
                return mid;
            }
        }

        return -1;
    }
}
