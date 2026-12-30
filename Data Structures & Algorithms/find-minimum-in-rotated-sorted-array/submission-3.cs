public class Solution {
    public int FindMin(int[] nums) {
        int left = 0, right = nums.Length - 1;
        while (left < right) {
            int mid = left + (right - left) / 2;
            if (nums[mid] > nums[right]) {
                left = mid + 1;   // min is in right half
            } else {
                right = mid;      // min is at mid or left of it
            }
        }
        return nums[left];
    }
}
