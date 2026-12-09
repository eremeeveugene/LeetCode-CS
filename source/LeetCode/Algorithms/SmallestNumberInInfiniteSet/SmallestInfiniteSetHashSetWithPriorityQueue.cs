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

namespace LeetCode.Algorithms.SmallestNumberInInfiniteSet;

/// <inheritdoc />
/// <remarks>
///     Every number from <c>_nextNumber</c> upward is still in the set; numbers added back below it are kept in a min-heap,
///     with a hash set guarding against duplicates.
/// </remarks>
public sealed class SmallestInfiniteSetHashSetWithPriorityQueue : ISmallestInfiniteSet
{
    private readonly HashSet<int> _addedBackNumbers = [];

    private readonly PriorityQueue<int, int> _addedBackNumbersQueue = new();

    private int _nextNumber = 1;

    /// <inheritdoc />
    /// <remarks>
    ///     Time complexity - O(log n)
    ///     Space complexity - O(1)
    /// </remarks>
    public int PopSmallest()
    {
        if (_addedBackNumbersQueue.TryDequeue(out var smallestAddedBackNumber, out _))
        {
            _addedBackNumbers.Remove(smallestAddedBackNumber);

            return smallestAddedBackNumber;
        }

        var smallestNumber = _nextNumber;

        _nextNumber++;

        return smallestNumber;
    }

    /// <inheritdoc />
    /// <remarks>
    ///     Time complexity - O(log n)
    ///     Space complexity - O(n)
    /// </remarks>
    public void AddBack(int num)
    {
        if (num < _nextNumber && _addedBackNumbers.Add(num))
        {
            _addedBackNumbersQueue.Enqueue(num, num);
        }
    }
}