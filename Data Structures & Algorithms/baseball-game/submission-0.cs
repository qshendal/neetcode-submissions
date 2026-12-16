public class Solution {
    public int CalPoints(string[] operations) {
        Stack<int> stack = new Stack<int>();

        foreach(string op in operations){
            if(op == "+"){
                int top = stack.Pop();
                int score = top + stack.Peek();
                stack.Push(top);
                stack.Push(score);
            }
            else if(op == "D"){
                stack.Push(stack.Peek() * 2);
            }
            else if(op == "C"){
                stack.Pop();
            }
            else{
                stack.Push(int.Parse(op));
            }
        }

        int sum = 0;

        foreach (int score in stack){
            sum+= score;
        }

        return sum;
    }
}