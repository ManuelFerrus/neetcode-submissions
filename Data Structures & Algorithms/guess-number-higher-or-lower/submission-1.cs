/** 
 * Forward declaration of guess API.
 * @param  num   your guess
 * @return 	     -1 if num is higher than the picked number
 *			      1 if num is lower than the picked number
 *               otherwise return 0
 * int guess(int num);
 */

public class Solution : GuessGame {
    public int GuessNumber(int n) {
        int lower = 0;
        int higher = n;

        while (lower <= higher)
        {
            uint mid = (uint)(lower + higher) / 2;

            int validation = guess((int)mid);

            if (validation < 0)
            {
                higher = (int)mid - 1;
            }
            else if (validation > 0)
            {
                lower = (int)mid + 1;
            }
            else
            {
                return (int)mid;
            }
        }

        return 0;
    }
}