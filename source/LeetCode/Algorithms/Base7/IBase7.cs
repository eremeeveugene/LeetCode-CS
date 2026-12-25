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

namespace LeetCode.Algorithms.Base7;

/// <summary>
///     https://leetcode.com/problems/base-7/description/
/// </summary>
public interface IBase7
{
    /// <summary>
    ///     Converts <paramref name="num" /> to its base 7 representation.
    /// </summary>
    /// <param name="num">The integer to convert.</param>
    /// <returns>The base 7 representation of <paramref name="num" />, prefixed with '-' when it is negative.</returns>
    string ConvertToBase7(int num);
}