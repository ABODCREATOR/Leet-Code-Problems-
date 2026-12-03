from typing import List


class Solution:
    def canCompleteCircuit(self, gas: List[int], cost: List[int]) -> int:
        n = len(gas)

        # Not enough gas overall -> impossible from any station
        if sum(cost) > sum(gas):
            return -1

        tank = 0    # gas in the tank since the current candidate start
        start = 0   # current candidate starting station

        for i in range(n):
            tank += gas[i] - cost[i]

            # Tank went negative: we can't reach station i + 1 from `start`
            # (nor from any station between start and i, see README).
            # Reset the tank and try i + 1 as the new start.
            if tank < 0:
                tank = 0
                start = i + 1

        return start
