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

namespace LeetCode.Algorithms.RLEIterator;

/// <summary>
///     https://leetcode.com/problems/rle-iterator/description/
/// </summary>
public interface IRLEIterator
{
    /// <summary>
    ///     Exhausts the next <paramref name="n" /> elements of the encoded sequence.
    /// </summary>
    /// <param name="n">The number of elements to exhaust.</param>
    /// <returns>The last element exhausted, or -1 if fewer than <paramref name="n" /> elements were left.</returns>
    int Next(int n);
}