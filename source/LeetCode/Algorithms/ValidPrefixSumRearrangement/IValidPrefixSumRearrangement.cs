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

/// <summary>
///     https://leetcode.com/problems/valid-prefix-sum-rearrangement/description/
/// </summary>
public interface IValidPrefixSumRearrangement
{
    /// <summary>
    ///     Rearranges <paramref name="nums" /> so that none of its prefix sums is equal to <paramref name="k" />.
    /// </summary>
    /// <param name="nums">The array of positive integers to rearrange.</param>
    /// <param name="k">The value that no prefix sum of the rearrangement may be equal to.</param>
    /// <returns>Any valid rearrangement of <paramref name="nums" />, or an empty array if no valid rearrangement exists.</returns>
    int[] RearrangeArray(int[] nums, long k);
}