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

namespace LeetCode.Algorithms.ValidPrefixSumRearrangement;

/// <inheritdoc />
public sealed class ValidPrefixSumRearrangementPartition : ValidPrefixSumRearrangementBase
{
    /// <inheritdoc />
    /// <remarks>
    ///     Time complexity - O(n)
    ///     Space complexity - O(1)
    /// </remarks>
    protected override int[] Arrange(int[] nums)
    {
        var n = nums.Length;

        var max = 0;

        for (var i = 0; i < n; i++)
        {
            var num = nums[i];

            max = Math.Max(max, num);
        }

        var writeIndex = 0;

        for (var i = 0; i < n; i++)
        {
            var num = nums[i];

            if (num == max)
            {
                continue;
            }

            nums[i] = nums[writeIndex];
            nums[writeIndex] = num;

            writeIndex++;
        }

        return nums;
    }
}