public class Solution {
    public bool IsPalindrome(string s) {
        s = s.ToUpper();
        int left = 0;
        int right = s.Length - 1;

        while (left < right)
        {
            char cLeft = s[left];
            char cRight = s[right];

            if (!char.IsLetterOrDigit(cLeft))
            {
                left++;
                continue;
            }
            if (!char.IsLetterOrDigit(cRight))
            {
                right--;
                continue;
            }

            if (cLeft != cRight)
            {
                return false;
            }

            left++;
            right--;
        }

        return true;
    }
}
