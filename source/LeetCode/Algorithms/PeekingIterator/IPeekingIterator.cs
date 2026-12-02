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

namespace LeetCode.Algorithms.PeekingIterator;

/// <summary>
///     https://leetcode.com/problems/peeking-iterator/description/
/// </summary>
public interface IPeekingIterator
{
    /// <summary>
    ///     Returns the next element in the iteration without advancing the iterator.
    /// </summary>
    /// <returns>The next element in the iteration.</returns>
    int Peek();

    /// <summary>
    ///     Returns the next element in the iteration and advances the iterator.
    /// </summary>
    /// <returns>The next element in the iteration.</returns>
    int Next();

    /// <summary>
    ///     Determines whether there are still elements left in the iteration.
    /// </summary>
    /// <returns><see langword="true" /> if there are still elements in the iteration; otherwise, <see langword="false" />.</returns>
    bool HasNext();
}