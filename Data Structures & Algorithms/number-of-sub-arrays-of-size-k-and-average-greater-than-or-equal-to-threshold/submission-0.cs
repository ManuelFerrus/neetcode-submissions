public class Solution {
    public int NumOfSubarrays(int[] arr, int k, int threshold) {
            int result = 0;

            int currAmount = 0;
            //first window
            for (int i = 0; i < k; i++)
            {
                currAmount += arr[i];
            }


            if (isUpperThreshold(currAmount, k, threshold))
            {
                result++;
            }

            for (int j = k; j < arr.Length; j++)
            {
                currAmount -= arr[Math.Max(0, j - k)];
                currAmount += arr[j];

                if (isUpperThreshold(currAmount, k, threshold))
                {
                    result++;
                }
            }

            return result;
        }

        public bool isUpperThreshold(int currAmount, int k, int threshold)
        {
            if ((currAmount / k) >= threshold)
            {
                return true;
            }

            return false;
    }
}