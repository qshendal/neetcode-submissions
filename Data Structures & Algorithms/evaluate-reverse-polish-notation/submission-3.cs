public class Solution {
    public int EvalRPN(string[] tokens)
    {

        Stack<int> stack = new Stack<int>();

        foreach (string token in tokens)
        {
            if (token == "+")
            {
                int a = stack.Pop();
                int b = stack.Pop();
                stack.Push(b + a);
            }
            else if (token == "-")
            {
                int a = stack.Pop();
                int b = stack.Pop();
                stack.Push(b - a); 
            }
            else if (token == "*")
            {
                int a = stack.Pop();
                int b = stack.Pop();
                stack.Push(b * a); 
            }
            else if (token == "/")
            {
                int a = stack.Pop();
                int b = stack.Pop();

                 if (a == 0)
                {
                    return 0;
                }

                stack.Push(b / a); 
            }
            else
            {
                stack.Push(int.Parse(token));
            }
        }
        
        return  stack.Pop();
    }
}
