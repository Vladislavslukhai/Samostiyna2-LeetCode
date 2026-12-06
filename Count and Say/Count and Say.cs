public class Solution {
    public string CountAndSay(int n) {
        string s = "1";
        for (int i = 1; i < n; i++) {
            var sb = new StringBuilder();
            for (int j = 0; j < s.Length; j++) {
                int count = 1;
                while (j + 1 < s.Length && s[j] == s[j + 1]) {
                    count++;
                    j++;
                }
                sb.Append(count).Append(s[j]);
            }
            s = sb.ToString();
        }
        return s;
    }
}
