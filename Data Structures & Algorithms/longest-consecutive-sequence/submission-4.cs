public class Solution {
    public int LongestConsecutive(int[] nums) {

        if(nums == null || nums.Length == 0){
            return 0;
        }

        Array.Sort(nums);
        int currentCount = 1;
        int maxCount = 1;

        for (int i = 0; i < nums.Length - 1; i++)
        {
            if(nums[i+1] == nums[i]){
                continue;
            }

            if (nums[i + 1] - nums[i] == 1)
            {
                currentCount++;
                if(currentCount > maxCount){
                    maxCount=currentCount;
                }
            }
            else
                currentCount = 1;
        }
        
        return  maxCount;
    }
}
