public class Solution {

    public string Encode(IList<string> strs) {
        var sb = new StringBuilder();
        foreach (var s in strs)
        {
            sb.Append(s.Length).Append('#').Append(s);
        }

        return sb.ToString();
    }

    public List<string> Decode(string s) {
        var res = new List<string>();
        int i =0;
        while (i<s.Length)
        {
            //find the #
            int j=i;
            while(s[j]!='#'){ j++; }

            // parse  the length
            int len = int.Parse(s.Substring(i,j-i));

            // skip past #
            j++;
            res.Add(s.Substring(j,len));
            i=j+len;
        }

        return res;
   }
}