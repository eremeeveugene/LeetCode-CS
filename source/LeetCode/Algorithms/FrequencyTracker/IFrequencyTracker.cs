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

namespace LeetCode.Algorithms.FrequencyTracker;

/// <summary>
///     https://leetcode.com/problems/frequency-tracker/description/
/// </summary>
public interface IFrequencyTracker
{
    /// <summary>
    ///     Adds <paramref name="number" /> to the data structure.
    /// </summary>
    /// <param name="number">The number to add.</param>
    void Add(int number);

    /// <summary>
    ///     Deletes one occurrence of <paramref name="number" /> from the data structure, if it is present.
    /// </summary>
    /// <param name="number">The number to delete one occurrence of.</param>
    void DeleteOne(int number);

    /// <summary>
    ///     Checks whether any number in the data structure occurs exactly <paramref name="frequency" /> times.
    /// </summary>
    /// <param name="frequency">The frequency to look for.</param>
    /// <returns><see langword="true" /> if some number occurs exactly <paramref name="frequency" /> times; otherwise, <see langword="false" />.</returns>
    bool HasFrequency(int frequency);
}