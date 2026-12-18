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
public sealed class MinimumSwapsToMoveZerosToEndTwoPointers : IMinimumSwapsToMoveZerosToEnd
{
    /// <inheritdoc />
    /// <remarks>
    ///     Time complexity - O(n)
    ///     Space complexity - O(1)
    /// </remarks>
    public int MinimumSwaps(int[] nums)
    {
        var n = nums.Length;

        var left = 0;
        var right = n - 1;

        var swapsCount = 0;

        while (left < right)
        {
            var leftNum = nums[left];

            if (leftNum > 0)
            {
                left++;

                continue;
            }

            var rightNum = nums[right];

            if (rightNum == 0)
            {
                right--;

                continue;
            }

            swapsCount++;

            left++;
            right--;
        }

        return swapsCount;
    }
}