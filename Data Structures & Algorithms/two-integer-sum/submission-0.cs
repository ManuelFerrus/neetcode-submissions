public class Solution {
    public int[] TwoSum(int[] nums, int target) {
        Dictionary <int, int> seen = new Dictionary <int, int>();
        for (int i =0; i <nums.Length;i++)
        {
            int needed = target - nums[i];
            if(seen.TryGetValue(needed, out int index))
            {
                return new int[]{index, i};
            }
            else
            {
                seen[nums[i]]=i;
            }
        }

        return new int[]{};
    }
}
