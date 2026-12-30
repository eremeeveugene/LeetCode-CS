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

using LeetCode.Core.Models;

namespace LeetCode.Algorithms.FlattenNestedListIterator;

/// <inheritdoc />
/// <remarks>
///     Flattens the whole nested list into a queue up front and dequeues the integers one by one.
/// </remarks>
public sealed class NestedIteratorQueue : INestedIterator
{
    private readonly Queue<int> _integersQueue = new();

    /// <summary>
    ///     Initializes a new iterator over the integers of <paramref name="nestedList" />.
    /// </summary>
    /// <param name="nestedList">The nested list to flatten.</param>
    /// <remarks>
    ///     Time complexity - O(n), where n is the total number of integers and lists
    ///     Space complexity - O(n)
    /// </remarks>
    public NestedIteratorQueue(IList<NestedInteger> nestedList)
    {
        Flatten(nestedList);
    }

    /// <inheritdoc />
    /// <remarks>
    ///     Time complexity - O(1)
    ///     Space complexity - O(1)
    /// </remarks>
    public bool HasNext()
    {
        return _integersQueue.Count > 0;
    }

    /// <inheritdoc />
    /// <remarks>
    ///     Time complexity - O(1)
    ///     Space complexity - O(1)
    /// </remarks>
    public int Next()
    {
        return _integersQueue.Dequeue();
    }

    /// <summary>
    ///     Appends every integer of a nested list to the queue in order, descending into nested lists recursively.
    /// </summary>
    /// <param name="nestedList">The nested list to flatten.</param>
    /// <remarks>
    ///     Time complexity - O(n), where n is the total number of integers and lists
    ///     Space complexity - O(n)
    /// </remarks>
    private void Flatten(IList<NestedInteger> nestedList)
    {
        var n = nestedList.Count;

        for (var i = 0; i < n; i++)
        {
            var nestedInteger = nestedList[i];

            if (nestedInteger.IsInteger())
            {
                var integer = nestedInteger.GetInteger();

                _integersQueue.Enqueue(integer);
            }
            else
            {
                var innerList = nestedInteger.GetList();

                Flatten(innerList);
            }
        }
    }
}