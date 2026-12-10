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
public sealed class ValidPrefixSumRearrangementBucketSort : IValidPrefixSumRearrangement
{
    /// <inheritdoc />
    /// <remarks>
    ///     Time complexity - O(n) average, O(n log n) worst case
    ///     Space complexity - O(n)
    /// </remarks>
    public int[] RearrangeArray(int[] nums, long k)
    {
        var sortedNums = BucketSort(nums);

        var n = sortedNums.Length;

        long prefixSum = 0;

        for (var i = 0; i < n; i++)
        {
            var num = sortedNums[i];

            prefixSum += num;

            if (prefixSum == k)
            {
                return RemoveForbiddenPrefix(sortedNums, i);
            }
        }

        return sortedNums;
    }

    /// <summary>
    ///     Sorts <paramref name="nums" /> by distributing its values into n equal-width buckets between the minimum and
    ///     the maximum value and sorting each bucket.
    /// </summary>
    /// <param name="nums">The array of positive integers to sort.</param>
    /// <returns>The values of <paramref name="nums" /> sorted in ascending order.</returns>
    /// <remarks>
    ///     Time complexity - O(n) average, O(n log n) worst case
    ///     Space complexity - O(n)
    /// </remarks>
    private static int[] BucketSort(int[] nums)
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

    /// <summary>
    ///     Breaks the only prefix of the sorted <paramref name="nums" /> whose sum is equal to k, which ends at
    ///     <paramref name="index" />, without creating another one.
    /// </summary>
    /// <param name="nums">The array sorted in ascending order.</param>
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