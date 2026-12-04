# 🪞 Mirror, Mirror: First Matching Character From Both Ends in O(n) — Why Checking Half the String Is Enough

> **Time:** `O(n)` | **Space:** `O(1)` | **Languages:** C++ · C# · Python3

## Problem in One Line
Given a string `s` of length `n`, return the smallest index `i` such that `s[i] == s[n - i - 1]`, or `-1` if no such index exists.

## The Idea

Index `i` is paired with its mirror `n - i - 1`. So we compare the first character with the last, the second with the second-to-last, and so on, moving inward. The first pair that matches gives the answer, because we scan indices in increasing order.

### Why only half of the string?
The pairs are symmetric: index `i` and index `n - i - 1` form the *same* pair as `n - i - 1` and `i`. Once `i` passes the middle, we would just re-check pairs we already saw (in reverse), and any match there would have been found earlier at the smaller index. So scanning `i` from `0` to `n / 2` is enough.

### The middle character (the easy-to-miss detail)
When `n` is **odd**, the middle index `m = n / 2` satisfies `m == n - m - 1`. It is compared with **itself**, so it *always* matches. That means:

- For odd `n`, the answer is **never** `-1`. It is at worst the middle index.
- That is why the loop must include `n / 2` (use `i <= n / 2`, not `i < n / 2`).

For **even** `n`, there is no middle character, so `-1` is possible. The extra iteration at `i = n / 2` is harmless: it compares `s[n/2]` with `s[n/2 - 1]`, a pair already checked at `i = n/2 - 1`, so it can never produce a new match.

## 🧪 Walkthrough

**Example 1:** `s = "abcacbd"`, `n = 7`

| i | s[i] | s[n - i - 1] | match? |
|---|------|--------------|--------|
| 0 | `a` | `d` | no |
| 1 | `b` | `b` | **yes** → return `1` |

**Example 2:** `s = "abc"`, `n = 3`

| i | s[i] | s[n - i - 1] | match? |
|---|------|--------------|--------|
| 0 | `a` | `c` | no |
| 1 | `b` | `b` | **yes** (middle, compared with itself) → return `1` |

**Example 3:** `s = "abcdab"`, `n = 6`

| i | s[i] | s[n - i - 1] | match? |
|---|------|--------------|--------|
| 0 | `a` | `b` | no |
| 1 | `b` | `a` | no |
| 2 | `c` | `d` | no |
| 3 | `d` | `c` | no |

No match found → return `-1`.

## 💻 Code

```cpp [sol1-C++]
class Solution {
public:
    int firstMatchingIndex(string s) {
        int n = s.size();

        for (int i = 0; i <= n / 2; i++) {
            if (s[i] == s[n - i - 1]) {
                return i;
            }
        }
        return -1;
    }
};
```
```csharp [sol1-C#]
public class Solution {
    public int FirstMatchingIndex(string s) {
        int n = s.Length;

        for (int i = 0; i <= n / 2; i++) {
            if (s[i] == s[n - i - 1]) {
                return i;
            }
        }
        return -1;
    }
}
```
```python [sol1-Python3]
class Solution:
    def firstMatchingIndex(self, s: str) -> int:
        n = len(s)

        for i in range(n // 2 + 1):
            if s[i] == s[n - i - 1]:
                return i
        return -1
```

## ⏱️ Complexity
- **Time:** `O(n)`, at most `n / 2 + 1` comparisons.
- **Space:** `O(1)`, only a couple of integer variables.

If this helped, an upvote means a lot! 🙌
