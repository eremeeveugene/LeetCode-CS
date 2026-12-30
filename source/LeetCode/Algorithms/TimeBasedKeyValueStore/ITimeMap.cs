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

namespace LeetCode.Algorithms.TimeBasedKeyValueStore;

/// <summary>
///     https://leetcode.com/problems/time-based-key-value-store/description/
/// </summary>
public interface ITimeMap
{
    /// <summary>
    ///     Stores the <paramref name="value" /> for the <paramref name="key" /> at the given <paramref name="timestamp" />.
    /// </summary>
    /// <param name="key">The key to store the value for.</param>
    /// <param name="value">The value to store.</param>
    /// <param name="timestamp">The time of the value, strictly greater than the timestamps of all previous calls.</param>
    void Set(string key, string value, int timestamp);

    /// <summary>
    ///     Returns the most recent value stored for the <paramref name="key" /> at or before the given
    ///     <paramref name="timestamp" />.
    /// </summary>
    /// <param name="key">The key to look up.</param>
    /// <param name="timestamp">The latest time a value may have been stored at.</param>
    /// <returns>The value with the largest timestamp not exceeding <paramref name="timestamp" />, or an empty string if none exists.</returns>
    string Get(string key, int timestamp);
}