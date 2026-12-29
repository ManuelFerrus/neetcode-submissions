/* The isBadVersion API is defined in the parent class VersionControl.
      bool IsBadVersion(int version); */

public class Solution : VersionControl {
    public int FirstBadVersion(int n) {
        int lower = 0;
        int higher = n;
        int firstBad = -1;

        while (lower <= higher)
        {
            uint mid = (uint)(lower + higher) / 2;
            int m = (int)mid;

            if (IsBadVersion(m))
            {
                higher = m - 1;
                firstBad = m;
            }
            else
            {
                lower = m + 1;
            }
        }

        return firstBad;
    }
}
