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

namespace LeetCode.Algorithms.ReplaceElementsInAnArray;

/// <summary>
///     https://leetcode.com/problems/replace-elements-in-an-array/description/
/// </summary>
public interface IReplaceElementsInAnArray
{
    /// <summary>
    ///     Applies every operation to <paramref name="nums" /> in order, replacing the value operations[i][0] with
    ///     operations[i][1].
    /// </summary>
    /// <param name="nums">The array of distinct positive integers to modify.</param>
    /// <param name="operations">
    ///     The replacements as [oldValue, newValue] pairs, where oldValue exists in the array and newValue does not
    ///     at the time of the operation.
    /// </param>
    /// <returns>The array obtained after applying all the operations.</returns>
    int[] ArrayChange(int[] nums, int[][] operations);
}