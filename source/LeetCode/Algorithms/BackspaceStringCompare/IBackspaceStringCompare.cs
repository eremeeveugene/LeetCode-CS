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

namespace LeetCode.Algorithms.BackspaceStringCompare;

/// <summary>
///     https://leetcode.com/problems/backspace-string-compare/description/
/// </summary>
public interface IBackspaceStringCompare
{
    /// <summary>
    ///     Determines whether <paramref name="s" /> and <paramref name="t" /> are equal when both are typed into empty
    ///     text editors, where '#' means a backspace character.
    /// </summary>
    /// <param name="s">The first typed string of lowercase letters and '#' characters.</param>
    /// <param name="t">The second typed string of lowercase letters and '#' characters.</param>
    /// <returns><c>true</c> if both strings produce the same text; otherwise, <c>false</c>.</returns>
    bool BackspaceCompare(string s, string t);
}