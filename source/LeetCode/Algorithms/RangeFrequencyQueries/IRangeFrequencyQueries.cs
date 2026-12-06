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

namespace LeetCode.Algorithms.RangeFrequencyQueries;

/// <summary>
///     https://leetcode.com/problems/range-frequency-queries/description/
/// </summary>
public interface IRangeFrequencyQueries
{
    /// <summary>
    ///     Returns the frequency of <paramref name="value" /> in the subarray from <paramref name="left" /> to
    ///     <paramref name="right" />, both inclusive.
    /// </summary>
    /// <param name="left">The starting index of the subarray, inclusive.</param>
    /// <param name="right">The ending index of the subarray, inclusive.</param>
    /// <param name="value">The value whose occurrences are counted.</param>
    /// <returns>The number of times <paramref name="value" /> occurs in the subarray.</returns>
    int Query(int left, int right, int value);
}