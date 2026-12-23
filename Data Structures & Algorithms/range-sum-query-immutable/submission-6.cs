public class NumArray {
    private int[] numArray = new int[]{};

    public NumArray(int[] nums) {
        numArray = new int[nums.Length];
        numArray = nums;
    }
    
    public int SumRange(int left, int right) {
        int addition=0;
        while (left <= right)
        {
            addition += numArray[left];
            left++;
        }

        return addition;
    }
}

/**
 * Your NumArray object will be instantiated and called as such:
 * NumArray obj = new NumArray(nums);
 * int param_1 = obj.SumRange(left,right);
 */