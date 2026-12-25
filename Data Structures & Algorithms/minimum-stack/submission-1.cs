public class MinStack {
    
    public Stack<int> stack;

    public MinStack() {
        stack = new Stack<int>();
    }
    
    public void Push(int val) {
        stack.Push(val);
    }
    
    public void Pop() {
        stack.Pop();
    }
    
    public int Top() {
        return stack.Peek();
    }
    
    public int GetMin() {
        int minVal = int.MaxValue;

        foreach (int v in stack)
        {
            minVal = Math.Min(minVal, v);
        }

        return minVal;
    }
}
