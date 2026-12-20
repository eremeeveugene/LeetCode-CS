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

/// <summary>
///     https://leetcode.com/problems/sum-of-subarray-ranges/description/
/// </summary>
public interface ISumOfSubarrayRanges
{
    /// <summary>
    ///     Sums the ranges (largest minus smallest element) of every non-empty contiguous subarray of
    ///     <paramref name="nums" />.
    /// </summary>
    /// <param name="nums">The array of integers whose subarray ranges are summed.</param>
    /// <returns>The sum of all subarray ranges of <paramref name="nums" />.</returns>
    long SubArrayRanges(int[] nums);
}