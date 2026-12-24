public class Solution {
    public int LongestConsecutive(int[] nums) {
        int longest =0;
        HashSet<int> values = new HashSet<int>(nums);

        foreach (int v in values)
        {
            if (!values.Contains(v-1)) // not the beggining
            {
                int length=1;
                while (values.Contains(v+length)) // contain the next
                {
                    length++;
                }
                longest = Math.Max(longest, length);
            }
        }

        return longest;
    }
}
