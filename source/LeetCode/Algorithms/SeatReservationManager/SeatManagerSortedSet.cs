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
///     Every unreserved seat is kept in a sorted set, so its minimum is always the next seat to reserve.
/// </remarks>
public sealed class SeatManagerSortedSet : ISeatManager
{
    private readonly SortedSet<int> _unreservedSeatNumbers = [];

    /// <summary>
    ///     Initializes a new seat manager with seats numbered from 1 to <paramref name="n" />, all of them available.
    /// </summary>
    /// <param name="n">The number of seats to manage.</param>
    /// <remarks>
    ///     Time complexity - O(n log n)
    ///     Space complexity - O(n)
    /// </remarks>
    public SeatManagerSortedSet(int n)
    {
        for (var seatNumber = 1; seatNumber <= n; seatNumber++)
        {
            _unreservedSeatNumbers.Add(seatNumber);
        }
    }

    /// <inheritdoc />
    /// <remarks>
    ///     Time complexity - O(log n)
    ///     Space complexity - O(1)
    /// </remarks>
    public int Reserve()
    {
        var seatNumber = _unreservedSeatNumbers.Min;

        _unreservedSeatNumbers.Remove(seatNumber);

        return seatNumber;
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