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

namespace LeetCode.Algorithms.BulbSwitcher2;

/// <summary>
///     https://leetcode.com/problems/bulb-switcher-ii/description/
/// </summary>
public interface IBulbSwitcher2
{
    /// <summary>
    ///     Counts the distinct bulb states reachable after exactly <paramref name="presses" /> button presses, where all
    ///     bulbs start on and the four buttons flip all, even-labeled, odd-labeled and <c>3k + 1</c>-labeled bulbs.
    /// </summary>
    /// <param name="n">The number of bulbs.</param>
    /// <param name="presses">The exact number of button presses to make.</param>
    /// <returns>The number of different possible states of the bulbs after all presses.</returns>
    int FlipLights(int n, int presses);
}