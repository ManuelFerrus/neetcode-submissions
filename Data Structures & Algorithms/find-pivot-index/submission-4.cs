public class Solution {
    public int PivotIndex(int[] nums) {
        int n = nums.Length;
        int[] prefix = new int[n + 1];   // prefix[i] = sum of nums[0..i-1]

        for (int i = 0; i < n; i++) {
            prefix[i + 1] = prefix[i] + nums[i];
        }

        int total = prefix[n];
        for (int i = 0; i < n; i++) {
            int leftSum  = prefix[i];              // sum of nums[0..i-1]
            int rightSum = total - prefix[i + 1];  // sum of nums[i+1..n-1]
            if (leftSum == rightSum) {
                return i;
            }
        }
        return -1;
    }
}