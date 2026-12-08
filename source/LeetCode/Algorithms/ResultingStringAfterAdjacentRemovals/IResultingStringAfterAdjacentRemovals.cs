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

namespace LeetCode.Algorithms.ResultingStringAfterAdjacentRemovals;

/// <summary>
///     https://leetcode.com/problems/resulting-string-after-adjacent-removals/description/
/// </summary>
public interface IResultingStringAfterAdjacentRemovals
{
    /// <summary>
    ///     Repeatedly removes the leftmost pair of adjacent characters in <paramref name="s" /> that are consecutive in
    ///     the circular alphabet ('a' and 'z' are also consecutive) until no such pair remains.
    /// </summary>
    /// <param name="s">The string of lowercase English letters to reduce.</param>
    /// <returns>The resulting string after no more adjacent consecutive pairs can be removed.</returns>
    string ResultingString(string s);
}