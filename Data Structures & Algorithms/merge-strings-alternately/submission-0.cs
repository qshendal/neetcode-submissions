public class Solution {
    public string MergeAlternately(string word1, string word2) {
        StringBuilder res = new StringBuilder(word1.Length + word2.Length);
        int i =0;

        while(i < word1.Length || i < word2.Length){
            if(i < word1.Length)
                res.Append(word1[i]);

            if(i < word2.Length)
                res.Append(word2[i]);

            i++;
        }

        return res.ToString();
    }
}