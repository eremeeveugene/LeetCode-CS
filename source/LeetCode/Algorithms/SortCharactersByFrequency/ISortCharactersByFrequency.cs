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

namespace LeetCode.Algorithms.SortCharactersByFrequency;

/// <summary>
///     https://leetcode.com/problems/sort-characters-by-frequency/description/
/// </summary>
public interface ISortCharactersByFrequency
{
    /// <summary>
    ///     Sorts the characters of <paramref name="s" /> in decreasing order of frequency; characters with the same
    ///     frequency are ordered by increasing character code.
    /// </summary>
    /// <param name="s">The string of English letters and digits to sort.</param>
    /// <returns>A string containing the characters of <paramref name="s" /> sorted by decreasing frequency.</returns>
    string FrequencySort(string s);
}