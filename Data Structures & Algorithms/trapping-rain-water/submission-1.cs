public class Solution {
    public int Trap(int[] height)
    {
        if (height == null || height.Length < 3)
            return 0;

        int left = 0;
        int right = height.Length - 1;
        int maxLeft = -1;
        int maxRight = -1;
        int sum = 0;

        while (left < right)
        {
            if (height[left] < height[right])
            {
                if (height[left] > maxLeft)
                {
                    maxLeft = height[left];
                }
                else
                {
                    sum += maxLeft - height[left];
                }

                left++;
            }
            else
            {
                if (height[right] > maxRight)
                {
                    maxRight = height[right];
                }
                else
                {
                    sum += maxRight - height[right];
                }

                right--;
            }
        }

        return sum;
        
    }
}
