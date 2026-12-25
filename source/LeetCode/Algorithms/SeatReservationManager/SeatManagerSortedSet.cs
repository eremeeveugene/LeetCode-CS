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
///     sorted set.
/// </remarks>
public sealed class SeatManagerSortedSet : ISeatManager
{
    private readonly SortedSet<int> _unreservedSeatNumbers = [];

    private int _nextSeatNumber = 1;

    /// <summary>
    ///     Initializes a new seat manager with seats numbered from 1 to <paramref name="n" />, all of them available.
    /// </summary>
    /// <param name="n">The number of seats to manage; unused, as a free seat is guaranteed on every reservation.</param>
    /// <remarks>
    ///     Time complexity - O(1)
    ///     Space complexity - O(1)
    /// </remarks>
    public SeatManagerSortedSet(int n)
    {
    }

    /// <inheritdoc />
    /// <remarks>
    ///     Time complexity - O(log n)
    ///     Space complexity - O(1)
    /// </remarks>
    public int Reserve()
    {
        if (_unreservedSeatNumbers.Count == 0)
        {
            var seatNumber = _nextSeatNumber;

            _nextSeatNumber++;

            return seatNumber;
        }

        var unreservedSeatNumber = _unreservedSeatNumbers.Min;

        _unreservedSeatNumbers.Remove(unreservedSeatNumber);

        return unreservedSeatNumber;
    }

    /// <inheritdoc />
    /// <remarks>
    ///     Time complexity - O(log n)
    ///     Space complexity - O(1)
    /// </remarks>
    public void Unreserve(int seatNumber)
    {
        _unreservedSeatNumbers.Add(seatNumber);
    }
}