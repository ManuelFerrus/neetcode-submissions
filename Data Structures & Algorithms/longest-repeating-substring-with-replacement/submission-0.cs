public class Solution {
    public int CharacterReplacement(string s, int k) {
        Dictionary<char, int> frequency = new Dictionary<char, int>();
        int maxf = 0, res = 0, L = 0;

        for (int R = 0; R < s.Length; R++)
        {
            if (frequency.ContainsKey(s[R]))
            {
                //update amount
                frequency[s[R]]++;
            }
            else
            {
                //insert a new row
                frequency[s[R]] = 1;
            }

            maxf = Math.Max(maxf, frequency[s[R]]);

            while ((R - L + 1) - maxf > k)
            {
                frequency[s[L]]--;
                L++;
            }

            res = Math.Max(res, R - L + 1);
        }

        return res;
    }
}
