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

namespace LeetCode.Algorithms.LongestMirrorSubsequence;

/// <summary>
///     https://leetcode.com/problems/longest-mirror-subsequence/description/
/// </summary>
public interface ILongestMirrorSubsequence
{
    /// <summary>
    ///     Finds the length of the longest subsequence whose first half sums to the same value as its second half,
    ///     ignoring the middle element when the length is odd.
    /// </summary>
    /// <param name="nums">The array of integers.</param>
    /// <returns>The length of the longest mirror subsequence.</returns>
    int LongestMirrorSubsequence(int[] nums);
}