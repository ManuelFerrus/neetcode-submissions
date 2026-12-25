public class Solution {
    public bool IsValid(string s) {
        if (s.Length%2!=0)
        {
            return false;
        }

        Stack<char> stack = new Stack<char>();

        for (int i = 0; i < s.Length; i++)
        {
            switch (s[i])
            {
                //add char into the stack
                case '(':
                case '[':
                case '{':
                    stack.Push(s[i]);
                    break;
                // validate if the remove value is pear of this one
                case ')':
                    if (stack.Count == 0 || stack.Pop() != '(')
                    {
                        return false;
                    }
                    break;
                case ']':
                    if (stack.Count == 0 || stack.Pop() != '[')
                    {
                        return false;
                    }
                    break;
                case '}':
                    if (stack.Count == 0 || stack.Pop() != '{')
                    {
                        return false;
                    }
                    break;
                default:
                    return false;
            }
        }
        if (stack.Count != 0)
        {
            return false;
        }
        else
        {
            return true;
        }
    }
}
