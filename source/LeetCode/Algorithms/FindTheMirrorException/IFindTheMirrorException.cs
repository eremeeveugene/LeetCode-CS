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

namespace LeetCode.Algorithms.FindTheMirrorException;

/// <summary>
///     https://leetcode.com/problems/find-the-mirror-exception/description/
/// </summary>
public interface IFindTheMirrorException
{
    /// <summary>
    ///     Finds the value in the array whose digit reversal (ignoring leading zeros) is not present in the array.
    /// </summary>
    /// <param name="nums">The array of integers.</param>
    /// <returns>The value of the Mirror Exception, or -1 if none exists.</returns>
    int FindMirrorException(int[] nums);
}