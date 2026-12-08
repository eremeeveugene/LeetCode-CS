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
public sealed class TimeNeededToReceiveCandyMath : ITimeNeededToReceiveCandy
{
    private const int BagSize = 12;
    private const int AdultsShare = 4;
    private const int ChildrenShare = 8;
    private const int BagInterval = 5;

    /// <inheritdoc />
    /// <remarks>
    ///     Time complexity - O(1)
    ///     Space complexity - O(1)
    /// </remarks>
    public int CandyDistribution(int numAdults, int numChildren)
    {
        var bobPosition = numChildren + 1;

        var fullAdultBags = numAdults / AdultsShare;
        var childrenServedInFullAdultBags = fullAdultBags * ChildrenShare;

        if (bobPosition <= childrenServedInFullAdultBags)
        {
            var bagsBeforeBob = (bobPosition - 1) / ChildrenShare;

            return bagsBeforeBob * BagInterval;
        }

        var leftoverAdults = numAdults % AdultsShare;
        var firstSharedBagChildrenCandies = BagSize - leftoverAdults;
        var positionAfterFullAdultBags = bobPosition - childrenServedInFullAdultBags;

        var extraBags = (positionAfterFullAdultBags - firstSharedBagChildrenCandies + BagSize - 1) / BagSize;

        return (fullAdultBags + extraBags) * BagInterval;
    }
}