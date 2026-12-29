public class Solution {
    public int MaxProfit(int[] prices) {
        int L = 0, R = 1;
        int maxProf = 0;

        while (R < prices.Length)
        {
            if (prices[L] < prices[R])
            {
                int profit = prices[R] - prices[L];
                maxProf = Math.Max(maxProf, profit);
            }
            else
            {
                L = R;
            }
            R++;
        }

        return maxProf;
    }
}
