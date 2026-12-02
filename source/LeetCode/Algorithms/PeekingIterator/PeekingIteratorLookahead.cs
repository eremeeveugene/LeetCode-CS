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

namespace LeetCode.Algorithms.PeekingIterator;

/// <inheritdoc />
public sealed class PeekingIteratorLookahead : IPeekingIterator
{
    private readonly IEnumerator<int> _iterator;
    private bool _hasNext = true;

    /// <summary>
    ///     Initializes a new instance of the <see cref="PeekingIteratorLookahead" /> class.
    /// </summary>
    /// <param name="iterator">The iterator, already positioned at the first element.</param>
    /// <remarks>
    ///     Time complexity - O(1)
    ///     Space complexity - O(1)
    /// </remarks>
    public PeekingIteratorLookahead(IEnumerator<int> iterator)
    {
        _iterator = iterator;
    }

    /// <inheritdoc />
    /// <remarks>
    ///     Time complexity - O(1)
    ///     Space complexity - O(1)
    /// </remarks>
    public int Peek()
    {
        return _iterator.Current;
    }

    /// <inheritdoc />
    /// <remarks>
    ///     Time complexity - O(1)
    ///     Space complexity - O(1)
    /// </remarks>
    public int Next()
    {
        var current = _iterator.Current;

        _hasNext = _iterator.MoveNext();

        return current;
    }

    /// <inheritdoc />
    /// <remarks>
    ///     Time complexity - O(1)
    ///     Space complexity - O(1)
    /// </remarks>
    public bool HasNext()
    {
        return _hasNext;
    }
}