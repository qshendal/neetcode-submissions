public class Solution {
    public bool IsPalindrome(string s) {
        char[] arr = s
            .Where(char.IsLetterOrDigit)
            .Select(char.ToLower)
            .ToArray();

        for (int left = 0, right = arr.Length-1; left < right; left++, right--)
        {
            if (arr[left] != arr[right])
            {
                return  false;
            }

        }
        
        return  true;
        
    }
}
