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

namespace LeetCode.Algorithms.MinimumSwapsToMoveZerosToEnd;

/// <summary>
///     https://leetcode.com/problems/minimum-swaps-to-move-zeros-to-end/description/
/// </summary>
public interface IMinimumSwapsToMoveZerosToEnd
{
    /// <summary>
    ///     Finds the minimum number of swaps of two distinct indices required to move all zeros to the end of the array.
    /// </summary>
    /// <param name="nums">The array of non-negative integers.</param>
    /// <returns>The minimum number of swap operations.</returns>
    int MinimumSwaps(int[] nums);
}