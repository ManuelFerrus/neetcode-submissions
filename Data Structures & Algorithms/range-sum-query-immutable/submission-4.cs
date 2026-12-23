public class NumArray {
    private int[] prefix;

    public NumArray(int[] nums) {
        prefix = new int[nums.Length];
        int cur = 0;
        for (int i = 0; i < nums.Length; i++) {
            cur += nums[i];
            prefix[i] = cur;
        }
    }

    public int SumRange(int left, int right) {
        int rightSum = prefix[right];
        int leftSum = left > 0 ? prefix[left - 1] : 0;
        return rightSum - leftSum;
    }
}