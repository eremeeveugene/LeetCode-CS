// --------------------------------------------------------------------------------
// Copyright (C) 2027 Eugene Eremeev (also known as Yevhenii Yeriemeieiv).
// All Rights Reserved.
// --------------------------------------------------------------------------------
// This software is the confidential and proprietary information of Eugene Eremeev
// (also known as Yevhenii Yeriemeieiv) ("Confidential Information"). You shall not
// disclose such Confidential Information and shall use it only in accordance with
// the terms of the license agreement you entered into with Eugene Eremeev (also
// known as Yevhenii Yeriemeieiv).
// --------------------------------------------------------------------------------

namespace LeetCode.Algorithms.MaximumReachableLevel;

/// <summary>
///     https://leetcode.com/problems/maximum-reachable-level/description/
/// </summary>
public interface IMaximumReachableLevel
{
    /// <summary>
    ///     Finds the maximum level achievable from level <paramref name="x" /> within <paramref name="t" /> minutes. The level
    ///     cannot exceed 100.
    /// </summary>
    /// <param name="x">The current level.</param>
    /// <param name="fastRate">The number of minutes required to advance from a level below 70.</param>
    /// <param name="slowRate">The number of minutes required to advance from level 70 or above.</param>
    /// <param name="t">The total available time in minutes.</param>
    /// <returns>The maximum achievable level.</returns>
    int MaxLevel(int x, int fastRate, int slowRate, int t);
}