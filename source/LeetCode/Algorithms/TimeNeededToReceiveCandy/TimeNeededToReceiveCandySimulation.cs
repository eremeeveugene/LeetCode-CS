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

namespace LeetCode.Algorithms.TimeNeededToReceiveCandy;

/// <inheritdoc />
public sealed class TimeNeededToReceiveCandySimulation : ITimeNeededToReceiveCandy
{
    private const int BagSize = 12;
    private const int AdultsShare = 4;
    private const int BagInterval = 5;

    /// <inheritdoc />
    /// <remarks>
    ///     Time complexity - O(n + m)
    ///     Space complexity - O(1)
    /// </remarks>
    public int CandyDistribution(int numAdults, int numChildren)
    {
        var remainingAdults = numAdults;
        var bobPosition = numChildren + 1;
        var time = 0;

        var servedAdults = Math.Min(remainingAdults, AdultsShare);
        var childrenCandies = BagSize - servedAdults;

        while (bobPosition > childrenCandies)
        {
            bobPosition -= childrenCandies;
            remainingAdults -= servedAdults;
            time += BagInterval;

            servedAdults = Math.Min(remainingAdults, AdultsShare);
            childrenCandies = BagSize - servedAdults;
        }

        return time;
    }
}