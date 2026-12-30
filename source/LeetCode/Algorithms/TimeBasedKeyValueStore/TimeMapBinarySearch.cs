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

/// <inheritdoc />
/// <remarks>
///     Stores the entries of each key in timestamp order and finds the latest suitable entry with a binary search.
/// </remarks>
public sealed class TimeMapBinarySearch : ITimeMap
{
    private readonly Dictionary<string, List<(int Timestamp, string Value)>> _keyToEntriesDictionary = [];

    /// <inheritdoc />
    /// <remarks>
    ///     Time complexity - O(1) amortized
    ///     Space complexity - O(1) amortized
    /// </remarks>
    public void Set(string key, string value, int timestamp)
    {
        if (!_keyToEntriesDictionary.TryGetValue(key, out var entries))
        {
            entries = [];

            _keyToEntriesDictionary[key] = entries;
        }

        entries.Add((timestamp, value));
    }

    /// <inheritdoc />
    /// <remarks>
    ///     Time complexity - O(log n), where n is the number of values stored for the key
    ///     Space complexity - O(1)
    /// </remarks>
    public string Get(string key, int timestamp)
    {
        if (!_keyToEntriesDictionary.TryGetValue(key, out var entries))
        {
            return string.Empty;
        }

        var upperBound = GetUpperBound(entries, timestamp);

        return upperBound == 0 ? string.Empty : entries[upperBound - 1].Value;
    }

    /// <summary>
    ///     Finds the position of the first entry in <paramref name="entries" /> stored after <paramref name="timestamp" />.
    /// </summary>
    /// <param name="entries">The entries sorted by timestamp in ascending order.</param>
    /// <param name="timestamp">The timestamp to search for.</param>
    /// <returns>The position of the first entry later than <paramref name="timestamp" />, or the count when none exists.</returns>
    /// <remarks>
    ///     Time complexity - O(log n)
    ///     Space complexity - O(1)
    /// </remarks>
    private static int GetUpperBound(List<(int Timestamp, string Value)> entries, int timestamp)
    {
        var low = 0;
        var high = entries.Count;

        while (low < high)
        {
            var middle = low + ((high - low) / 2);

            if (entries[middle].Timestamp <= timestamp)
            {
                low = middle + 1;
            }
            else
            {
                high = middle;
            }
        }

        return low;
    }
}