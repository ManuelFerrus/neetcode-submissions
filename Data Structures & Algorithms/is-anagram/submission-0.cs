public class Solution {
    public bool IsAnagram(string s, string t) {
        if (s.Length != t.Length)
        {
            return false;
        }
        else
        {
            Dictionary <char, int> sChars = new Dictionary<char, int>();
            Dictionary <char, int> tChars = new Dictionary<char, int>();
            for (int i=0; i < s.Length;i++)
            {
                if(sChars.TryGetValue(s[i], out int amountS)) //get amount
                {
                    sChars[s[i]] = amountS + 1; // increase
                }
                else
                {
                    sChars[s[i]]=1; // add new enter
                }

                if(tChars.TryGetValue(t[i], out int amountT)) //get amount
                {
                    tChars[t[i]] = amountT + 1; // increase
                }
                else
                {
                    tChars[t[i]]=1; // add new enter
                }
            }

            // read and compare both dictionaries
            foreach(var row in sChars)
            {
                //verify if the key exist in both dictionaries
                if (tChars.TryGetValue(row.Key, out int amount))
                {
                    //compare amount
                    if  (row.Value != amount)
                    {
                        return false;
                    }
                }
                else
                {
                    return false; //doesn´t exist
                }
            }

            return true;
        }
    }
}
