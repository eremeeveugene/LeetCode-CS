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

namespace LeetCode.Algorithms.MinimumAverageDifference;

/// <summary>
///     https://leetcode.com/problems/minimum-average-difference/description/
/// </summary>
public interface IMinimumAverageDifference
{
    /// <summary>
    ///     Finds the index i whose average difference, the absolute difference between the rounded-down average of the
    ///     first i + 1 elements and the rounded-down average of the remaining elements, is minimal.
    /// </summary>
    /// <param name="nums">The array of non-negative integers.</param>
    /// <returns>The smallest index with the minimum average difference.</returns>
    int MinimumAverageDifference(int[] nums);
}