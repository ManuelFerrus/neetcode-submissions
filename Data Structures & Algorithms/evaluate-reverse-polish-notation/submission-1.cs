public class Solution {
    public int EvalRPN(string[] tokens) {
        int result = 0;

        Stack<int> amount = new Stack<int>();

        foreach (string op in tokens)
        {
            int n = 0;
            switch (op)
            {
                case "+":
                    n = amount.Pop();
                    result = amount.Pop() + n;
                    amount.Push(result);
                    break;
                case "-":
                    n = amount.Pop();
                    result = amount.Pop() - n;
                    amount.Push(result);
                    break;
                case "*":
                    n = amount.Pop();
                    result = amount.Pop() * n;
                    amount.Push(result);
                    break;
                case "/":
                    n = amount.Pop();
                    result = amount.Pop() / n;
                    amount.Push(result);
                    break;
                default:
                    if (int.TryParse(op, out n))
                    {
                        amount.Push(n);
                    }
                    break;
            }
        }

        if (amount.Count == 1)
        {
            result = amount.Pop();
        }

        return result;
    }
}
