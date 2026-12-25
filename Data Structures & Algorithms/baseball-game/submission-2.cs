public class Solution {
    public int CalPoints(string[] operations) {
        int finalScore = 0;
        Stack<int> result = new Stack<int>();
        foreach (string op in operations)
        {
            bool increaseScore = false;
            int score = 0;
            //Apply rules
            switch (op.ToUpper())
            {
                case "+": // sum of the two previous
                    int prev = result.Pop();
                    score = result.Peek() + prev;
                    result.Push(prev);
                    increaseScore = true;
                    break;
                case "D": // double of the prev score
                    score = result.Peek() * 2;
                    increaseScore = true;
                    break;
                case "C": // remove the prev score
                    score = result.Pop();
                    finalScore -= score;
                    break;
                default:
                    if (int.TryParse(op, out score))
                    {
                        increaseScore = true;
                    }
                    break;
            }
            if (increaseScore)
            {
                result.Push(score);
                finalScore += score;
            }
        }

        return finalScore;
    }
}