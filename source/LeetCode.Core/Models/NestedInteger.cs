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

namespace LeetCode.Core.Models;

/// <summary>
///     Definition for an element that holds either a single integer or a nested list
/// </summary>
public sealed class NestedInteger
{
    private readonly int _value;
    private readonly bool _isInteger;
    private readonly IList<NestedInteger> _list;

    /// <summary>
    ///     Initializes a new instance of the <see cref="NestedInteger" /> class that holds a single integer.
    /// </summary>
    /// <param name="value">The integer to hold.</param>
    public NestedInteger(int value)
    {
        _value = value;
        _isInteger = true;
        _list = [];
    }

    /// <summary>
    ///     Initializes a new instance of the <see cref="NestedInteger" /> class that holds a nested list.
    /// </summary>
    /// <param name="list">The nested list to hold.</param>
    public NestedInteger(IList<NestedInteger> list)
    {
        _list = list;
    }

    /// <summary>
    ///     Determines whether this element holds a single integer rather than a nested list.
    /// </summary>
    /// <returns><see langword="true" /> if this element holds a single integer; otherwise, <see langword="false" />.</returns>
    public bool IsInteger()
    {
        return _isInteger;
    }

    /// <summary>
    ///     Returns the single integer that this element holds.
    /// </summary>
    /// <returns>The integer, or 0 if this element holds a nested list.</returns>
    public int GetInteger()
    {
        return _value;
    }

    /// <summary>
    ///     Returns the nested list that this element holds.
    /// </summary>
    /// <returns>The nested list, or an empty list if this element holds a single integer.</returns>
    public IList<NestedInteger> GetList()
    {
        return _list;
    }
}