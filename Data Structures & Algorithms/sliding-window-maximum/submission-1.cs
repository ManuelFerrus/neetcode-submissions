public class Solution {
    public int[] MaxSlidingWindow(int[] nums, int k) {
        List<int> result = new List<int>();
        List<int> window = new List<int>();
        int currmax = int.MinValue;

        for (int i = 0; i < k; i++)
        {
            currmax = Math.Max(currmax, nums[i]);
            window.Add(nums[i]);
        }

        result.Add(currmax);

        for (int i = k; i < nums.Length; i++)
        {
            window.Remove(nums[i - k]);
            window.Add(nums[i]);

            // in case that the currmax where remove, get a new one based on the new window
            if (nums[i - k] == currmax)
            {
                currmax = int.MinValue;
                foreach (int v in window)
                {
                    currmax = Math.Max(currmax, v);
                }
            }
            else
            {
                currmax = Math.Max(currmax, nums[i]);
            }

            result.Add(currmax);
        }

        return result.ToArray();
    }
}
