public class Solution {
    public IList<string> GenerateParenthesis(int n) {
        var res = new List<string>();
        var current = new char[2 * n];

        void Backtrack(int open, int close) {
            if (open + close == 2 * n) {
                res.Add(new string(current));
                return;
            }
            if (open < n) {
                current[open + close] = '(';
                Backtrack(open + 1, close);
            }
            if (close < open) {
                current[open + close] = ')';
                Backtrack(open, close + 1);
            }
        }

        Backtrack(0, 0);
        return res;
    }
}
