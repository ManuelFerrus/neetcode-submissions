public class Solution {
    public bool ContainsNearbyDuplicate(int[] nums, int k) {
        HashSet<int> uniques = new HashSet<int>();

        int l = 0;

        for (int r = 0; r < nums.Length; r++)
        {
            if ((r - l) > k)
            {
                uniques.Remove(nums[l]);
                l++;
            }

            if (!uniques.Add(nums[r]))
            {
                return true;
            }
        }

        return false;
    }
}