public class Solution {
    public int Trap(int[] height) {
        int result = 0;
        int left = 0;
        int right = height.Length - 1;
        int maxLeft = height[left];
        int maxRight = height[right];

        while (left < right)
        {
            if (maxLeft < maxRight)
            {
                left++;
                maxLeft = Math.Max(maxLeft, height[left]);
                result += maxLeft - height[left];
            }
            else
            {
                right--;
                maxRight = Math.Max(maxRight, height[right]);
                result += maxRight - height[right];
            }
        }

        return result;
    }
}
