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

namespace LeetCode.Algorithms.FlattenNestedListIterator;

/// <summary>
///     https://leetcode.com/problems/flatten-nested-list-iterator/description/
/// </summary>
public interface INestedIterator
{
    /// <summary>
    ///     Determines whether there are still integers left in the nested list.
    /// </summary>
    /// <returns><see langword="true" /> if there are still integers in the nested list; otherwise, <see langword="false" />.</returns>
    bool HasNext();

    /// <summary>
    ///     Returns the next integer in the nested list and advances the iterator.
    /// </summary>
    /// <returns>The next integer in the nested list.</returns>
    int Next();
}