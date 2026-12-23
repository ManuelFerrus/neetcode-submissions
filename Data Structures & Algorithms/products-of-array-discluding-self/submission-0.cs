public class Solution {
    public int[] ProductExceptSelf(int[] nums) {
        int leftProd=1;
        int []res = new int[nums.Length];
        for (int left = 0; left<nums.Length;left++)
        {
            res[left]=leftProd;
            leftProd*=nums[left];
        }

        int rightProd=1;
        for (int right = nums.Length-1; right>=0;right--)
        {
            res[right]*=rightProd;
            rightProd*=nums[right];
        }

        return res;
    }
}
