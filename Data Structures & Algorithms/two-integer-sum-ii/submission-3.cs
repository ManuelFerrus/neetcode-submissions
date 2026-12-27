public class Solution {
    public int[] TwoSum(int[] numbers, int target) {
        int left = 0;
        int right = numbers.Length - 1;

        while (left < right)
        {
            int addition = numbers[left] + numbers[right];
            if (addition > target)
            {
                right--;
            }
            else if (addition<target)
            {
                left++;
            }
            else
            {
                return new int[] { left + 1, right + 1 };
            }
        }

        return new int[] { };
    }
}
