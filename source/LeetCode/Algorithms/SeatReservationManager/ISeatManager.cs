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

/// <summary>
///     https://leetcode.com/problems/seat-reservation-manager/description/
/// </summary>
public interface ISeatManager
{
    /// <summary>
    ///     Reserves the smallest-numbered unreserved seat.
    /// </summary>
    /// <returns>The number of the seat that was reserved.</returns>
    int Reserve();

    /// <summary>
    ///     Unreserves the seat with the given <paramref name="seatNumber" />.
    /// </summary>
    /// <param name="seatNumber">The number of the reserved seat to make available again.</param>
    void Unreserve(int seatNumber);
}