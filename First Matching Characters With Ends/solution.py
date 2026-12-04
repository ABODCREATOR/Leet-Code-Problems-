class Solution:
    def firstMatchingIndex(self, s: str) -> int:
        n = len(s)

        # Only indices up to the middle need checking: past it, the pairs repeat in reverse.
        # For odd n the middle index mirrors itself, so it always matches.
        for i in range(n // 2 + 1):
            if s[i] == s[n - i - 1]:
                return i
        return -1
