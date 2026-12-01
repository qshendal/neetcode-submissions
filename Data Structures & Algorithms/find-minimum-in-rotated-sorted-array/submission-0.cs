public class Solution {
    public int FindMin(int[] nums)
    {
        int left = 0;
        int right = nums.Length - 1;

        while (left < right)
        {
            int middle = left + (right - left) / 2;
            if (nums[middle] > nums[right])
            {
                left = middle + 1;
            }
            else
            {
                right = middle;
            }
        }
        
        return  nums[left];
    }
}
