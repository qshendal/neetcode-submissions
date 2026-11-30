public class Solution {
        public int MaxArea(int[] heights)
    {
        int left = 0;
        int right = heights.Length - 1;

        int max = 0;

        while (left < right)
        {
            int wigth = right - left;
            int height = Math.Min(heights[left], heights[right]);
            int currArea = wigth * height;

            if (currArea > max)
            {
                max = currArea;
            }

            if (heights[left] < heights[right])
            {
                left++;
            }
            else
                right--;
            
        }

        return max;
    }
}
