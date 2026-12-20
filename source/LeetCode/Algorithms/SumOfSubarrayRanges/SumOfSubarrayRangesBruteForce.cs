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

namespace LeetCode.Algorithms.SumOfSubarrayRanges;

/// <inheritdoc />
public sealed class SumOfSubarrayRangesBruteForce : ISumOfSubarrayRanges
{
    /// <inheritdoc />
    /// <remarks>
    ///     Time complexity - O(n^2)
    ///     Space complexity - O(1)
    /// </remarks>
    public long SubArrayRanges(int[] nums)
    {
        var n = nums.Length;

        long rangesSum = 0;

        for (var i = 0; i < n; i++)
        {
            var min = nums[i];
            var max = nums[i];

            for (var j = i + 1; j < n; j++)
            {
                var num = nums[j];

                min = Math.Min(min, num);
                max = Math.Max(max, num);

                rangesSum += (long)max - min;
            }
        }

        return rangesSum;
    }
}