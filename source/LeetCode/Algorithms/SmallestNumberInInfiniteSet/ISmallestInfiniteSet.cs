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

namespace LeetCode.Algorithms.SmallestNumberInInfiniteSet;

/// <summary>
///     https://leetcode.com/problems/smallest-number-in-infinite-set/description/
/// </summary>
public interface ISmallestInfiniteSet
{
    /// <summary>
    ///     Removes and returns the smallest integer contained in the infinite set.
    /// </summary>
    /// <returns>The smallest integer that was contained in the infinite set.</returns>
    int PopSmallest();

    /// <summary>
    ///     Adds <paramref name="num" /> back into the infinite set if it is not already in it.
    /// </summary>
    /// <param name="num">The positive integer to add back.</param>
    void AddBack(int num);
}