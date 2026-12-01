public class MinStack
{

    private Stack<int> stack;
    private Stack<int> minStack;

    public MinStack()
    {
        stack = new Stack<int>();
        minStack = new Stack<int>();
    }
    
    public void Push(int val) {
        stack.Push(val);
        int currMin = minStack.Count == 0 ? val : Math.Min(val, minStack.Peek());
        minStack.Push(currMin);
    }
    
    public void Pop()
    {
        stack.Pop();
        minStack.Pop();

    }
    
    public int Top() {
        return  stack.Peek();
    }
    
    public int GetMin() {
        return  minStack.Peek();
    }
}