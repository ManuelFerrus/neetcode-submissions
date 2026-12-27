public class Solution {
    public int[] TwoSum(int[] numbers, int target) {
        Dictionary<int, int> seen = new Dictionary<int, int>();

        for (int i = 0; i < numbers.Length; i++)
        {
            int needed = target - numbers[i];
            if (seen.TryGetValue(needed, out int index))
            {
                return new int[] { index, i + 1 };
            }
            seen[numbers[i]] = i + 1;
        }

        return new int[] { };
    }
}
