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

namespace LeetCode.Algorithms.SeatReservationManager;

/// <inheritdoc />
/// <remarks>
///     Every seat from <c>_nextSeatNumber</c> upward has never been reserved; seats unreserved below it are kept in a
///     min-heap.
/// </remarks>
public sealed class SeatManagerPriorityQueue : ISeatManager
{
    private readonly PriorityQueue<int, int> _unreservedSeatNumbersQueue;

    private int _nextSeatNumber = 1;

    /// <summary>
    ///     Initializes a new seat manager with seats numbered from 1 to <paramref name="n" />, all of them available.
    /// </summary>
    /// <param name="n">The number of seats to manage.</param>
    /// <remarks>
    ///     Time complexity - O(n)
    ///     Space complexity - O(n)
    /// </remarks>
    public SeatManagerPriorityQueue(int n)
    {
        _unreservedSeatNumbersQueue = new PriorityQueue<int, int>(n);
    }

    /// <inheritdoc />
    /// <remarks>
    ///     Time complexity - O(log n)
    ///     Space complexity - O(1)
    /// </remarks>
    public int Reserve()
    {
        if (_unreservedSeatNumbersQueue.TryDequeue(out var unreservedSeatNumber, out _))
        {
            return unreservedSeatNumber;
        }

        var seatNumber = _nextSeatNumber;

        _nextSeatNumber++;

        return seatNumber;
    }

    /// <inheritdoc />
    /// <remarks>
    ///     Time complexity - O(log n)
    ///     Space complexity - O(1)
    /// </remarks>
    public void Unreserve(int seatNumber)
    {
        _unreservedSeatNumbersQueue.Enqueue(seatNumber, seatNumber);
    }
}