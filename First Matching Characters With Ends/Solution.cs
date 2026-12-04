public class Solution {
    public int FirstMatchingIndex(string s) {
        int n = s.Length;

        // Only indices up to the middle need checking: past it, the pairs repeat in reverse.
        // For odd n the middle index mirrors itself, so it always matches.
        for (int i = 0; i <= n / 2; i++) {
            if (s[i] == s[n - i - 1]) {
                return i;
            }
        }
        return -1;
    }
}
