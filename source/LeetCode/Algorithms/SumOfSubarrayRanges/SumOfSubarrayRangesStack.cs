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
/// <remarks>
///     The sum of ranges equals the sum of subarray maximums minus the sum of subarray minimums. Each sum is built with a
///     monotonic stack: the subarrays ending at index i take their extreme from i back to the previous index holding a
///     stronger extreme, and reuse that index's ending sum for everything earlier.
/// </remarks>
public sealed class SumOfSubarrayRangesStack : ISumOfSubarrayRanges
{
    /// <inheritdoc />
    /// <remarks>
    ///     Time complexity - O(n)
    ///     Space complexity - O(n)
    /// </remarks>
    public long SubArrayRanges(int[] nums)
    {
        var maximumsSum = SumOfSubarrayMaximums(nums);
        var minimumsSum = SumOfSubarrayMinimums(nums);

        return maximumsSum - minimumsSum;
    }

    /// <summary>
    ///     Sums the largest element of every non-empty contiguous subarray of <paramref name="nums" />.
    /// </summary>
    /// <param name="nums">The array of integers whose subarray maximums are summed.</param>
    /// <returns>The sum of all subarray maximums of <paramref name="nums" />.</returns>
    /// <remarks>
    ///     Time complexity - O(n)
    ///     Space complexity - O(n)
    /// </remarks>
    private static long SumOfSubarrayMaximums(int[] nums)
    {
        var n = nums.Length;

        Span<int> stack = stackalloc int[n];
        Span<long> endingSums = stackalloc long[n];

        var stackSize = 0;

        long maximumsSum = 0;

        for (var i = 0; i < n; i++)
        {
            var num = nums[i];

            while (stackSize > 0 && nums[stack[stackSize - 1]] <= num)
            {
                stackSize--;
            }

            var previousIndex = -1;
            long previousEndingSum = 0;

            if (stackSize > 0)
            {
                previousIndex = stack[stackSize - 1];
                previousEndingSum = endingSums[previousIndex];
            }

            endingSums[i] = previousEndingSum + ((long)num * (i - previousIndex));
            maximumsSum += endingSums[i];

            stack[stackSize] = i;
            stackSize++;
        }

        return maximumsSum;
    }

    /// <summary>
    ///     Sums the smallest element of every non-empty contiguous subarray of <paramref name="nums" />.
    /// </summary>
    /// <param name="nums">The array of integers whose subarray minimums are summed.</param>
    /// <returns>The sum of all subarray minimums of <paramref name="nums" />.</returns>
    /// <remarks>
    ///     Time complexity - O(n)
    ///     Space complexity - O(n)
    /// </remarks>
    private static long SumOfSubarrayMinimums(int[] nums)
    {
        var n = nums.Length;

        Span<int> stack = stackalloc int[n];
        Span<long> endingSums = stackalloc long[n];

        var stackSize = 0;

        long minimumsSum = 0;

        for (var i = 0; i < n; i++)
        {
            var num = nums[i];

            while (stackSize > 0 && nums[stack[stackSize - 1]] >= num)
            {
                stackSize--;
            }

            var previousIndex = -1;
            long previousEndingSum = 0;

            if (stackSize > 0)
            {
                previousIndex = stack[stackSize - 1];
                previousEndingSum = endingSums[previousIndex];
            }

            endingSums[i] = previousEndingSum + ((long)num * (i - previousIndex));
            minimumsSum += endingSums[i];

            stack[stackSize] = i;
            stackSize++;
        }

        return minimumsSum;
    }
}