/* The isBadVersion API is defined in the parent class VersionControl.
      bool IsBadVersion(int version); */

public class Solution : VersionControl {
    public int FirstBadVersion(int n) {
        int lower = 1, higher = n;
        while (lower < higher)
        {
            int m = lower + (higher - lower) / 2;
            if (IsBadVersion(m))
            {
                higher = m;      // answer could be m, keep it
            }
            else
            {
                lower = m + 1;   // m is good, skip it
            }
        }
        return lower;
    }
}
