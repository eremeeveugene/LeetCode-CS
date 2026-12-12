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

namespace LeetCode.Algorithms.MinimumAverageDifference;

/// <inheritdoc />
public sealed class MinimumAverageDifferencePrefixSum : IMinimumAverageDifference
{
    /// <inheritdoc />
    /// <remarks>
    ///     Time complexity - O(n)
    ///     Space complexity - O(1)
    /// </remarks>
    public int MinimumAverageDifference(int[] nums)
    {
        var n = nums.Length;

        long totalSum = 0;

        for (var i = 0; i < n; i++)
        {
            var num = nums[i];

            totalSum += num;
        }

        long leftSum = 0;
        var minAverageDifference = long.MaxValue;
        var result = 0;

        for (var i = 0; i < n; i++)
        {
            var num = nums[i];

            leftSum += num;

            var leftCount = i + 1;
            var rightCount = n - leftCount;

            var leftAverage = leftSum / leftCount;
            var rightAverage = rightCount == 0 ? 0 : (totalSum - leftSum) / rightCount;

            var averageDifference = Math.Abs(leftAverage - rightAverage);

            if (averageDifference < minAverageDifference)
            {
                minAverageDifference = averageDifference;
                result = i;
            }
        }

        return result;
    }
}