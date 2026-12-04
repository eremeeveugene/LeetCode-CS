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

namespace LeetCode.Algorithms.MinStack;

/// <summary>
///     https://leetcode.com/problems/min-stack/description/
/// </summary>
public interface IMinStack
{
    /// <summary>
    ///     Pushes <paramref name="val" /> onto the top of the stack.
    /// </summary>
    /// <param name="val">The element to push.</param>
    void Push(int val);

    /// <summary>
    ///     Removes the element on the top of the stack.
    /// </summary>
    void Pop();

    /// <summary>
    ///     Returns the element on the top of the stack without removing it.
    /// </summary>
    /// <returns>The element on the top of the stack.</returns>
    int Top();

    /// <summary>
    ///     Returns the minimum element in the stack.
    /// </summary>
    /// <returns>The minimum element currently in the stack.</returns>
    int GetMin();
}