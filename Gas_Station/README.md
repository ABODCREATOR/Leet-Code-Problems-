# 🔥 One Pass, Zero Backtracking: Gas Station in O(n) — The `start = i + 1` Trick Explained 🔥

> **Time:** `O(n)` | **Space:** `O(1)` | **Languages:** C++ · C# · Python3

## Problem in One Line
There are `n` gas stations on a circle. At station `i` you gain `gas[i]` and spend `cost[i]` to reach the next one. Find the starting station that lets you complete the full loop, or return `-1`.

## The Idea (Two Observations)

### 1️⃣ Can a solution exist at all?
If the total gas is less than the total cost, no starting point can ever work:

```
sum(gas) < sum(cost)  ->  return -1
```

If `sum(gas) >= sum(cost)`, a valid start is **guaranteed** to exist (and it is unique). That guarantee is what makes step 2 safe.

### 2️⃣ Where do we start? (Greedy)
Walk through the stations once, keeping:
- `tank`: gas accumulated since the current candidate start
- `start`: the current candidate (initially `0`)

At each station: `tank += gas[i] - cost[i]`.

If `tank < 0`, we can't reach station `i + 1` from `start`, so:

```
tank  = 0
start = i + 1
```

## 🤔 Why `start = i + 1`? (The Part Everyone Asks About)

When the tank goes negative at station `i`, **no station between `start` and `i` can be a valid start**:

- Every station `k` in `[start, i]` was reached with `tank >= 0` (a non-negative surplus from the stations before it).
- Starting at `k` instead means we lose that surplus and arrive with **less or equal** gas than before, so we would fail at `i` (or earlier) anyway.

So the whole range `[start, i]` is eliminated in one shot, and the next possible candidate is `i + 1`. That is why we never need to go back and re-check anything.

We also reset `tank` to `0` (not leave it negative) because we are starting a fresh trip from `i + 1` with an empty tank, and `0` is the lowest meaningful tank value.

### Can `start` ever reach `n` (out of bounds)?
No. If the last station also failed, every candidate was eliminated, which only happens when `sum(gas) < sum(cost)`. We already returned `-1` for that case in step 1, so `start` is always in `[0, n - 1]`.

## 🧪 Walkthrough

```
gas  = [1, 2, 3, 4, 5]
cost = [3, 4, 5, 1, 2]
```

`sum(gas) = 15`, `sum(cost) = 15`, so a solution exists.

| i | gas[i] - cost[i] | tank | action |
|---|------------------|------|--------|
| 0 | -2 | -2 | reset, `start = 1` |
| 1 | -2 | -2 | reset, `start = 2` |
| 2 | -2 | -2 | reset, `start = 3` |
| 3 | +3 | 3 | continue |
| 4 | +3 | 6 | continue |

**Answer: `3`**

## 💻 Code

### C++
```cpp
class Solution {
public:
    int canCompleteCircuit(vector<int>& gas, vector<int>& cost) {
        int n = gas.size();

        int totalGas = 0, totalCost = 0;
        for (int x : gas)  totalGas  += x;
        for (int x : cost) totalCost += x;
        if (totalCost > totalGas) return -1;

        int tank = 0, start = 0;
        for (int i = 0; i < n; i++) {
            tank += gas[i] - cost[i];
            if (tank < 0) {
                tank = 0;
                start = i + 1;
            }
        }
        return start;
    }
};
```

### C#
```csharp
public class Solution {
    public int CanCompleteCircuit(int[] gas, int[] cost) {
        int n = gas.Length;

        int totalGas = 0, totalCost = 0;
        foreach (int x in gas)  totalGas  += x;
        foreach (int x in cost) totalCost += x;
        if (totalCost > totalGas) return -1;

        int tank = 0, start = 0;
        for (int i = 0; i < n; i++) {
            tank += gas[i] - cost[i];
            if (tank < 0) {
                tank = 0;
                start = i + 1;
            }
        }
        return start;
    }
}
```

### Python3
```python
class Solution:
    def canCompleteCircuit(self, gas: List[int], cost: List[int]) -> int:
        if sum(cost) > sum(gas):
            return -1

        tank = 0
        start = 0
        for i in range(len(gas)):
            tank += gas[i] - cost[i]
            if tank < 0:
                tank = 0
                start = i + 1
        return start
```

## ⏱️ Complexity
- **Time:** `O(n)`, a couple of linear passes over the arrays.
- **Space:** `O(1)`, just a few integers.

If this helped, an upvote means a lot! 🙌
