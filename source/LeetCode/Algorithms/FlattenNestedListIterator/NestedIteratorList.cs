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
///     Flattens the whole nested list into a list up front and walks it by index.
/// </remarks>
public sealed class NestedIteratorList : INestedIterator
{
    private readonly List<int> _integers = [];

    private int _currentIndex;

    /// <summary>
    ///     Initializes a new iterator over the integers of <paramref name="nestedList" />.
    /// </summary>
    /// <param name="nestedList">The nested list to flatten.</param>
    /// <remarks>
    ///     Time complexity - O(n), where n is the total number of integers and lists
    ///     Space complexity - O(n)
    /// </remarks>
    public NestedIteratorList(IList<NestedInteger> nestedList)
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
        return _currentIndex < _integers.Count;
    }

    /// <inheritdoc />
    /// <remarks>
    ///     Time complexity - O(1)
    ///     Space complexity - O(1)
    /// </remarks>
    public int Next()
    {
        var integer = _integers[_currentIndex];

        _currentIndex++;

        return integer;
    }

    /// <summary>
    ///     Appends every integer of a nested list to the list in order, descending into nested lists recursively.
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

                _integers.Add(integer);
            }
            else
            {
                var innerList = nestedInteger.GetList();

                Flatten(innerList);
            }
        }
    }
}