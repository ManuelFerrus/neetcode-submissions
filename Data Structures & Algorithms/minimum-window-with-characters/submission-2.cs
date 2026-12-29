public class Solution {
    public string MinWindow(string s, string t) {
        if (t.Length == 0) return "";

        var countT = new Dictionary<char, int>();
        foreach (char c in t)
            countT[c] = countT.ContainsKey(c) ? countT[c] + 1 : 1;

        var window = new Dictionary<char, int>();
        int have = 0, need = countT.Count;
        int minLen = int.MaxValue, left = 0, subStart = 0;

        for (int r = 0; r < s.Length; r++)
        {
            window[s[r]] = window.ContainsKey(s[r]) ? window[s[r]] + 1 : 1;

            if (countT.ContainsKey(s[r]) && window[s[r]] == countT[s[r]])
            {
                have++;
            }

            while (have == need)
            {
                if (r - left + 1 < minLen)
                {
                    minLen = r - left + 1;
                    subStart = left;
                }

                window[s[left]]--;
                if (countT.ContainsKey(s[left]) && window[s[left]] < countT[s[left]])
                {
                    have--;
                }
                left++;
            }
        }

        return minLen == int.MaxValue ? "" : s.Substring(subStart, minLen);
    }
}
