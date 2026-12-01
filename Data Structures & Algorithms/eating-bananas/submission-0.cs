public class Solution {
    public int MinEatingSpeed(int[] piles, int h)
    {
        int left = 1;
        int right = piles.Max();
        int res = right;

        while (left <= right)
        {
            int middle = left +(right - left) / 2;

            if (canFinish(piles, h, middle))
            {
                res = middle;
                right = middle - 1;
            }
            else
            {
                left = middle + 1;
            }

        }

        return res;
    }

    public bool canFinish(int[] piles, int h, int k)
    {
        long total = 0;

        foreach (var pile in piles)
        {
            total += (pile + k - 1) / k;
            if (total > h)
                return false;
        }

        return total <= h;
    }
}
