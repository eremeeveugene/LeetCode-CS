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

namespace LeetCode.Algorithms.MaximumProductOfThreeElementsAfterOneReplacement;

/// <inheritdoc />
public sealed class MaximumProductOfThreeElementsAfterOneReplacementGreedy : IMaximumProductOfThreeElementsAfterOneReplacement
{
    private const long ReplacementValue = 100000;

    /// <inheritdoc />
    /// <remarks>
    ///     Time complexity - O(n)
    ///     Space complexity - O(1)
    /// </remarks>
    public long MaxProduct(int[] nums)
    {
        var n = nums.Length;

        var largestAbsoluteValue = 0;
        var secondLargestAbsoluteValue = 0;

        for (var i = 0; i < n; i++)
        {
            var num = nums[i];

            var absoluteValue = Math.Abs(num);

            if (absoluteValue > largestAbsoluteValue)
            {
                secondLargestAbsoluteValue = largestAbsoluteValue;
                largestAbsoluteValue = absoluteValue;
            }
            else
            {
                secondLargestAbsoluteValue = Math.Max(secondLargestAbsoluteValue, absoluteValue);
            }
        }

        return (long)largestAbsoluteValue * secondLargestAbsoluteValue * ReplacementValue;
    }
}