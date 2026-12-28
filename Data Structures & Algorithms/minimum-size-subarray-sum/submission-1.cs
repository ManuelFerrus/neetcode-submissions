public class Solution {
    public int MinSubArrayLen(int target, int[] nums) {
        int L = 0, currSum = 0;
        int MinLen = int.MaxValue;

        for (int R = 0; R < nums.Length; R++)
        {
            currSum += nums[R];
            while (currSum >= target)
            {
                MinLen = Math.Min(MinLen, R - L + 1);
                currSum -= nums[L];
                L++;
            }
        }

        return MinLen == int.MaxValue ? 0 : MinLen;
    }
}