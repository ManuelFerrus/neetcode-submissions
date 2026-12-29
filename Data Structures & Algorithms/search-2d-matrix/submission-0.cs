public class Solution {
    public bool SearchMatrix(int[][] matrix, int target) {
        int LowerRow = 0;
        int HigherRow = matrix.Length - 1; // number of rows

        while (LowerRow <= HigherRow)
        {
            int MiddleRow = (LowerRow + HigherRow) / 2;
            int LowerCol = 0;
            int HigherCol = matrix[0].Length - 1; // number of columns

            //verify if the targer is betwen the row scope
            if (target < matrix[MiddleRow][LowerCol]) // target lower than the lowest value in this range
            {
                HigherRow = MiddleRow - 1;
            }
            else if (target > matrix[MiddleRow][HigherCol]) // target upper than the higher value supported
            {
                LowerRow = MiddleRow + 1;
            }
            else
            {
                while (LowerCol <= HigherCol)
                {
                    // the target is in this row range
                    int MiddleCol = (LowerCol + HigherCol) / 2;
                    if (target > matrix[MiddleRow][MiddleCol])
                    {
                        LowerCol = MiddleCol + 1;
                    }
                    else if (target < matrix[MiddleRow][MiddleCol])
                    {
                        HigherCol = MiddleCol - 1;
                    }
                    else
                    {
                        return true;
                    }
                }

                return false; // target not found
            }
        }

        return false;
    }
}
