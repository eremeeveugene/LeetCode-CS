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
public sealed class ValidPrefixSumRearrangementBucketSort : ValidPrefixSumRearrangementBase
{
    /// <inheritdoc />
    /// <remarks>
    ///     Time complexity - O(n) average, O(n log n) worst case
    ///     Space complexity - O(n)
    /// </remarks>
    protected override int[] Arrange(int[] nums)
    {
        var n = nums.Length;

        var min = nums[0];
        var max = nums[0];

        for (var i = 1; i < n; i++)
        {
            var num = nums[i];

            min = Math.Min(min, num);
            max = Math.Max(max, num);
        }

        var range = max - min;

        if (range == 0)
        {
            return nums;
        }

        Span<int> bucketStarts = stackalloc int[n + 1];

        for (var i = 0; i < n; i++)
        {
            var num = nums[i];

            var bucketIndex = GetBucketIndex(num, min, range, n);

            bucketStarts[bucketIndex]++;
        }

        for (var i = 1; i < n; i++)
        {
            bucketStarts[i] += bucketStarts[i - 1];
        }

        bucketStarts[n] = n;

        var sortedNums = new int[n];

        for (var i = 0; i < n; i++)
        {
            var num = nums[i];

            var bucketIndex = GetBucketIndex(num, min, range, n);

            bucketStarts[bucketIndex]--;

            var writeIndex = bucketStarts[bucketIndex];

            sortedNums[writeIndex] = num;
        }

        for (var i = 0; i < n; i++)
        {
            var bucketStart = bucketStarts[i];
            var bucketLength = bucketStarts[i + 1] - bucketStart;

            Array.Sort(sortedNums, bucketStart, bucketLength);
        }

        return sortedNums;
    }

    /// <summary>
    ///     Maps <paramref name="num" /> to one of <paramref name="n" /> equal-width buckets covering the values from
    ///     <paramref name="min" /> to <paramref name="min" /> + <paramref name="range" />.
    /// </summary>
    /// <param name="num">The value to place into a bucket.</param>
    /// <param name="min">The minimum value of the array.</param>
    /// <param name="range">The difference between the maximum and the minimum value of the array.</param>
    /// <param name="n">The number of buckets.</param>
    /// <returns>The index of the bucket for <paramref name="num" />, from 0 to <paramref name="n" /> - 1.</returns>
    /// <remarks>
    ///     Time complexity - O(1)
    ///     Space complexity - O(1)
    /// </remarks>
    private static int GetBucketIndex(int num, int min, int range, int n)
    {
        return (int)((long)(num - min) * (n - 1) / range);
    }
}