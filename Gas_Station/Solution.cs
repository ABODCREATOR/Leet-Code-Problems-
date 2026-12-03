public class Solution {
    public int CanCompleteCircuit(int[] gas, int[] cost) {
        int n = gas.Length;

        // Total gas available vs. total gas required for the full circuit
        int totalGas = 0, totalCost = 0;
        foreach (int x in gas)  totalGas  += x;
        foreach (int x in cost) totalCost += x;

        // Not enough gas overall -> impossible from any station
        if (totalCost > totalGas) return -1;

        int tank = 0;   // gas in the tank since the current candidate start
        int start = 0;  // current candidate starting station

        for (int i = 0; i < n; i++) {
            tank += gas[i] - cost[i];

            // Tank went negative: we can't reach station i + 1 from `start`
            // (nor from any station between start and i, see README).
            // Reset the tank and try i + 1 as the new start.
            if (tank < 0) {
                tank = 0;
                start = i + 1;
            }
        }
        return start;
    }
}
