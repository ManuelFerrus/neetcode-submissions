public class Solution {
    public int[] GetConcatenation(int[] nums) {
        int[] ans = new int[nums.Length * 2];
        for(int i=0; i < nums.Length; i++)
        {
            ans[i]=nums[i];
            ans[i+nums.Length]=nums[i];
        }

        return ans;
    }
}

/*
i   nums    IndexAns    ans
0   1       0           1
1   4       1            4
2   1       2            1
3   2       3            2
            4            1
            5            4
            6            1
            7            2
*/