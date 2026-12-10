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
public sealed class ValidPrefixSumRearrangementPartition : IValidPrefixSumRearrangement
{
    /// <inheritdoc />
    /// <remarks>
    ///     Time complexity - O(n)
    ///     Space complexity - O(1)
    /// </remarks>
    public int[] RearrangeArray(int[] nums, long k)
    {
        var n = nums.Length;

        MoveMaxToEnd(nums);

        long prefixSum = 0;

        for (var i = 0; i < n; i++)
        {
            var num = nums[i];

            prefixSum += num;

            if (prefixSum == k)
            {
                return RemoveForbiddenPrefix(nums, i);
            }
        }

        return nums;
    }

    /// <summary>
    ///     Moves every occurrence of the maximum value of <paramref name="nums" /> to the end of the array.
    /// </summary>
    /// <param name="nums">The array of positive integers to partition.</param>
    /// <remarks>
    ///     Time complexity - O(n)
    ///     Space complexity - O(1)
    /// </remarks>
    private static void MoveMaxToEnd(int[] nums)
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
    }

    /// <summary>
    ///     Breaks the only prefix of <paramref name="nums" /> whose sum is equal to k, which ends at
    ///     <paramref name="index" />, without creating another one.
    /// </summary>
    /// <param name="nums">The array with every occurrence of its maximum value at the end.</param>
    /// <param name="index">The index where the prefix whose sum is equal to k ends.</param>
    /// <returns>The valid rearrangement of <paramref name="nums" />, or an empty array if none exists.</returns>
    /// <remarks>
    ///     Time complexity - O(1)
    ///     Space complexity - O(1)
    /// </remarks>
    private static int[] RemoveForbiddenPrefix(int[] nums, int index)
    {
        var n = nums.Length;
        var lastIndex = n - 1;

        if (index == lastIndex)
        {
            return [];
        }

        var num = nums[index];
        var lastNum = nums[lastIndex];

        if (num < lastNum)
        {
            nums[index] = lastNum;
            nums[lastIndex] = num;

            return nums;
        }

        var firstNum = nums[0];

        if (firstNum == lastNum)
        {
            return [];
        }

        nums[0] = lastNum;
        nums[lastIndex] = firstNum;

        return nums;
    }
}