public class Solution {
    public int NumOfSubarrays(int[] arr, int k, int threshold) {
            int result = 0;
            int currAmount = 0;

            for (int i = 0; i < k - 1; i++)
            {
                currAmount += arr[i];
            }

            for (int l = 0; l <= arr.Length - k; l++)
            {
                currAmount += arr[l + k - 1];

                if ((currAmount / k) >= threshold)
                {
                    result++;
                }

                currAmount -= arr[l];

            }

            return result;
    }
}