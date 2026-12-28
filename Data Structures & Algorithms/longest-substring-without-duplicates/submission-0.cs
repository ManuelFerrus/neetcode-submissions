public class Solution {
    public int LengthOfLongestSubstring(string s) {
        int longest = 0;
        int L = 0;
        HashSet<char> uniques = new HashSet<char>();

        for (int R = 0; R < s.Length; R++)
        {
            if (uniques.Add(s[R]))
            {
                longest = Math.Max(longest, uniques.Count);
                continue;
            }
            else
            {
                while (uniques.Contains(s[R]))
                {
                    uniques.Remove(s[L]);
                    L++;
                }
                uniques.Add(s[R]);
                longest = Math.Max(longest, uniques.Count);
            }
        }

        return longest;
    }
}
