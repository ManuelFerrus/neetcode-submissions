public class Solution {
    public int PivotIndex(int[] nums) {
        int[] prefix = new int [nums.Length];
        
        int total=0;
        for (int i =0; i < nums.Length; i++)
        {
            total+=nums[i];
        }

        int leftSum=0;
        for (int i =0; i < prefix.Length; i++)
        {
            int rightSum = total -nums[i]-leftSum;
            if (leftSum==rightSum)
            {
                return i;
            }
            leftSum+=nums[i];
        }
        return -1;
    }
}