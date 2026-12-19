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

namespace LeetCode.Algorithms.MapSumPairs;

/// <summary>
///     https://leetcode.com/problems/map-sum-pairs/description/
/// </summary>
public interface IMapSumPairs
{
    /// <summary>
    ///     Inserts the <paramref name="key" />-<paramref name="val" /> pair into the map, overriding the value if the
    ///     <paramref name="key" /> already exists.
    /// </summary>
    /// <param name="key">The key to insert.</param>
    /// <param name="val">The value to associate with <paramref name="key" />.</param>
    void Insert(string key, int val);

    /// <summary>
    ///     Returns the sum of the values of all keys that start with <paramref name="prefix" />.
    /// </summary>
    /// <param name="prefix">The prefix to match keys against.</param>
    /// <returns>The sum of the values of all keys that start with <paramref name="prefix" />.</returns>
    int Sum(string prefix);
}