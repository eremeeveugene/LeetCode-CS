// --------------------------------------------------------------------------------
// Copyright (C) 2026 Eugene Eremeev (also known as Yevhenii Yeriemeieiv).
// All Rights Reserved.
// --------------------------------------------------------------------------------
// This software is the confidential and proprietary information of Eugene Eremeev
// (also known as Yevhenii Yeriemeieiv) ("Confidential Information"). You shall not
// disclose such Confidential Information and shall use it only in accordance with
// the terms of the license agreement you entered into with Eugene Eremeev (also
// known as Yevhenii Yeriemeieiv).
// --------------------------------------------------------------------------------

namespace LeetCode.Algorithms.ReplaceElementsInAnArray;

/// <inheritdoc />
public sealed class ReplaceElementsInAnArrayLookup : IReplaceElementsInAnArray
{
    private const int MaxStackAllocLength = 1024;

    /// <inheritdoc />
    /// <remarks>
    ///     Time complexity - O(n + m)
    ///     Space complexity - O(k), where k is the maximum value
    /// </remarks>
    public int[] ArrayChange(int[] nums, int[][] operations)
    {
        var n = nums.Length;
        var m = operations.Length;

        var maxValue = 0;

        for (var i = 0; i < n; i++)
        {
            var num = nums[i];

            maxValue = Math.Max(maxValue, num);
        }

        for (var i = 0; i < m; i++)
        {
            var operation = operations[i];

            var newValue = operation[1];

            maxValue = Math.Max(maxValue, newValue);
        }

        var lookupLength = maxValue + 1;

        Span<int> valueToIndex = lookupLength <= MaxStackAllocLength ? stackalloc int[lookupLength] : new int[lookupLength];

        for (var i = 0; i < n; i++)
        {
            var num = nums[i];

            valueToIndex[num] = i;
        }

        for (var i = 0; i < m; i++)
        {
            var operation = operations[i];

            var oldValue = operation[0];
            var newValue = operation[1];

            var index = valueToIndex[oldValue];

            nums[index] = newValue;

            valueToIndex[newValue] = index;
        }

        return nums;
    }
}
