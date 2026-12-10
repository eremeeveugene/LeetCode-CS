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
public sealed class ReplaceElementsInAnArrayDictionary : IReplaceElementsInAnArray
{
    /// <inheritdoc />
    /// <remarks>
    ///     Time complexity - O(n + m)
    ///     Space complexity - O(n)
    /// </remarks>
    public int[] ArrayChange(int[] nums, int[][] operations)
    {
        var n = nums.Length;

        var valueToIndexDictionary = new Dictionary<int, int>(n);

        for (var i = 0; i < n; i++)
        {
            var num = nums[i];

            valueToIndexDictionary[num] = i;
        }

        for (var i = 0; i < operations.Length; i++)
        {
            var operation = operations[i];

            var oldValue = operation[0];
            var newValue = operation[1];

            valueToIndexDictionary.Remove(oldValue, out var index);

            nums[index] = newValue;

            valueToIndexDictionary[newValue] = index;
        }

        return nums;
    }
}