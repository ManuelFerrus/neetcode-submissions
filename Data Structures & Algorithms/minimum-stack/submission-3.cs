public class MinStack {
    
    public Stack<int> stack;
    int min = int.MaxValue;

    public MinStack() {
        stack = new Stack<int>();
    }
    
    public void Push(int val) {
        stack.Push(val);
        min = Math.Min(min, val);
    }
    
    public void Pop() {
        //only when the min value was deleted is necessary get a new one
        if (stack.Pop() == min)
        {
            int minVal = int.MaxValue;
            foreach (int v in stack)
            {
                minVal = Math.Min(minVal, v);
            }
            min = minVal;
        }
    }
    
    public int Top() {
        return stack.Peek();
    }
    
    public int GetMin() {
        return min;
    }
}
