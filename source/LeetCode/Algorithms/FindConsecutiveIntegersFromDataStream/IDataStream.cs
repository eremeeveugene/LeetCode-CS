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

namespace LeetCode.Algorithms.FindConsecutiveIntegersFromDataStream;

/// <summary>
///     https://leetcode.com/problems/find-consecutive-integers-from-a-data-stream/description/
/// </summary>
public interface IDataStream
{
    /// <summary>
    ///     Adds <paramref name="num" /> to the stream and checks whether the last k integers are equal to the target value.
    /// </summary>
    /// <param name="num">The integer to add to the stream.</param>
    /// <returns>
    ///     <c>true</c> if the last k integers are equal to the target value; <c>false</c> if they are not or if the stream
    ///     has fewer than k integers.
    /// </returns>
    bool Consec(int num);
}