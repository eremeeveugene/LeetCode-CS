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
///     Keeps the unvisited elements on a stack and unpacks lists lazily, so that the top is always the next integer.
/// </remarks>
public sealed class NestedIteratorStack : INestedIterator
{
    private readonly Stack<NestedInteger> _nestedIntegersStack = new();

    /// <summary>
    ///     Initializes a new iterator over the integers of <paramref name="nestedList" />.
    /// </summary>
    /// <param name="nestedList">The nested list to flatten.</param>
    /// <remarks>
    ///     Time complexity - O(n), where n is the total number of integers and lists
    ///     Space complexity - O(n)
    /// </remarks>
    public NestedIteratorStack(IList<NestedInteger> nestedList)
    {
        PushList(nestedList);

        MoveToNextInteger();
    }

    /// <inheritdoc />
    /// <remarks>
    ///     Time complexity - O(1)
    ///     Space complexity - O(1)
    /// </remarks>
    public bool HasNext()
    {
        return _nestedIntegersStack.Count > 0;
    }

    /// <inheritdoc />
    /// <remarks>
    ///     Time complexity - O(1) amortized
    ///     Space complexity - O(n), where n is the total number of integers and lists
    /// </remarks>
    public int Next()
    {
        var nestedInteger = _nestedIntegersStack.Pop();

        MoveToNextInteger();

        return nestedInteger.GetInteger();
    }

    /// <summary>
    ///     Unpacks lists from the top of the stack until the top is an integer or the stack is empty.
    /// </summary>
    /// <remarks>
    ///     Time complexity - O(n), where n is the total number of integers and lists
    ///     Space complexity - O(n)
    /// </remarks>
    private void MoveToNextInteger()
    {
        while (_nestedIntegersStack.TryPeek(out var nestedInteger) && !nestedInteger.IsInteger())
        {
            _nestedIntegersStack.Pop();

            var nestedList = nestedInteger.GetList();

            PushList(nestedList);
        }
    }

    /// <summary>
    ///     Pushes the elements of a list onto the stack in reverse order, so that the first element ends up on top.
    /// </summary>
    /// <param name="nestedList">The list whose elements to push.</param>
    /// <remarks>
    ///     Time complexity - O(k), where k is the length of the list
    ///     Space complexity - O(k)
    /// </remarks>
    private void PushList(IList<NestedInteger> nestedList)
    {
        for (var i = nestedList.Count - 1; i >= 0; i--)
        {
            var nestedInteger = nestedList[i];

            _nestedIntegersStack.Push(nestedInteger);
        }
    }
}