public class Solution {
    public int MinSubArrayLen(int target, int[] nums) {
        int L = 0;
        int R = 0;
        int MinLen = int.MaxValue;
        int currSum = 0;

        while (L < nums.Length)
        {
            if (R < nums.Length)
            {
                currSum += nums[R];
                while (currSum >= target)
                {
                    MinLen = Math.Min(MinLen, R - L + 1);
                    currSum -= nums[L];
                    L++;
                }
                R++;
            }
            else
            {
                currSum -= nums[L];

                while (currSum >= target)
                {
                    MinLen = Math.Min(MinLen, R - L + 1);
                    currSum -= nums[L];
                    L++;
                }
                L++;
            }

        }

        return MinLen == int.MaxValue ? 0 : MinLen;
    }
}