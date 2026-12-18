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

namespace LeetCode.Algorithms.MinimumSwapsToMoveZerosToEnd;

/// <inheritdoc />
public sealed class MinimumSwapsToMoveZerosToEndCounting : IMinimumSwapsToMoveZerosToEnd
{
    /// <inheritdoc />
    /// <remarks>
    ///     Time complexity - O(n)
    ///     Space complexity - O(1)
    /// </remarks>
    public int MinimumSwaps(int[] nums)
    {
        var n = nums.Length;

        var zerosCount = 0;

        for (var i = 0; i < n; i++)
        {
            var num = nums[i];

            if (num == 0)
            {
                zerosCount++;
            }
        }

        var tailZerosCount = 0;

        for (var i = n - zerosCount; i < n; i++)
        {
            var num = nums[i];

            if (num == 0)
            {
                tailZerosCount++;
            }
        }

        return zerosCount - tailZerosCount;
    }
}