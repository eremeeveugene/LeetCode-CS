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

/// <summary>
///     https://leetcode.com/problems/time-needed-to-receive-candy/description/
/// </summary>
public interface ITimeNeededToReceiveCandy
{
    /// <summary>
    ///     Every 5 minutes, starting at time 0, a bag of 12 candies is split between an adults' queue (4 candies) and a
    ///     children's queue (8 candies), with any share a queue cannot use going to the other queue. Bob stands in the
    ///     children's queue behind <paramref name="numChildren" /> other children.
    /// </summary>
    /// <param name="numAdults">The number of adults in the adults' queue.</param>
    /// <param name="numChildren">The number of children ahead of Bob in the children's queue.</param>
    /// <returns>The time, in minutes, at which Bob receives his candy.</returns>
    int CandyDistribution(int numAdults, int numChildren);
}