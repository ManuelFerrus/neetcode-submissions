public class Solution {
    public int MaxArea(int[] heights) {
        int maxVolum = 0;
        int left = 0;
        int right = heights.Length - 1;

        while (left < right)
        {
            int minHeight = Math.Min(heights[left], heights[right]);
            int distance = right - left;
            maxVolum = Math.Max(maxVolum, (minHeight * distance));

            //update the lower hight
            if (heights[left] < heights[right])
            {
                left++;
            }
            else
            {
                right--;
            }
        }

        return maxVolum;
    }
}
