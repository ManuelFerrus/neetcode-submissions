public class Solution {
    public int MinEatingSpeed(int[] piles, int h) {
        int result = int.MaxValue;
        int lower = 1;
        int higher = piles.Max();

        // in case that we have the same number of piles and hour, koko must eat the higher number of bananas as possible per hour
        if (piles.Length == h)
        {
            return higher;
        }

        while (lower <= higher)
        {
            uint umid = (uint)(lower + higher) / 2; // avoid negatives
            int mid = (int)umid;
            int currentHours = 0;
            for (int i = 0; i < piles.Length; i++)
            {
                currentHours += (int)Math.Ceiling((double)piles[i] / mid);
                if (currentHours > h)
                {
                    break;//early stopped
                }
            }

            if (currentHours <= h)
            {
                result = Math.Min(result, mid);
                higher = mid - 1; // another attempt, searching for a lower
            }
            else
            {
                lower = mid + 1;
            }
        }

        return result;
    }
}
