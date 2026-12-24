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

namespace LeetCode.Algorithms.BulbSwitcher;

/// <summary>
///     https://leetcode.com/problems/bulb-switcher/description/
/// </summary>
public interface IBulbSwitcher
{
    /// <summary>
    ///     Counts the bulbs that are on after <paramref name="n" /> rounds, where all bulbs start off and round <c>i</c>
    ///     toggles every <c>i</c>-th bulb.
    /// </summary>
    /// <param name="n">The number of bulbs and the number of rounds.</param>
    /// <returns>The number of bulbs that are on after the last round.</returns>
    int BulbSwitch(int n);
}