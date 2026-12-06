public class Solution {
    public IList<string> LetterCombinations(string digits) {
        var res = new List<string>();
        if (string.IsNullOrEmpty(digits)) return res;

        string[] map = { "", "", "abc", "def", "ghi", "jkl", "mno", "pqrs", "tuv", "wxyz" };
        var current = new char[digits.Length];

        void Backtrack(int index) {
            if (index == digits.Length) {
                res.Add(new string(current));
                return;
            }
            foreach (char c in map[digits[index] - '0']) {
                current[index] = c;
                Backtrack(index + 1);
            }
        }

        Backtrack(0);
        return res;
    }
}
