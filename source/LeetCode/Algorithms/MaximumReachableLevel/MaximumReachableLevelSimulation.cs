// --------------------------------------------------------------------------------
// Copyright (C) 2027 Eugene Eremeev (also known as Yevhenii Yeriemeieiv).
// All Rights Reserved.
// --------------------------------------------------------------------------------
// This software is the confidential and proprietary information of Eugene Eremeev
// (also known as Yevhenii Yeriemeieiv) ("Confidential Information"). You shall not
// disclose such Confidential Information and shall use it only in accordance with
// the terms of the license agreement you entered into with Eugene Eremeev (also
// known as Yevhenii Yeriemeieiv).
// --------------------------------------------------------------------------------

namespace LeetCode.Algorithms.MaximumReachableLevel;

/// <inheritdoc />
public sealed class MaximumReachableLevelSimulation : IMaximumReachableLevel
{
    private const int SlowRateStartLevel = 70;
    private const int LevelLimit = 100;

    /// <inheritdoc />
    /// <remarks>
    ///     Time complexity - O(1)
    ///     Space complexity - O(1)
    /// </remarks>
    public int MaxLevel(int x, int fastRate, int slowRate, int t)
    {
        var level = x;
        var remainingTime = t;

        while (level < LevelLimit)
        {
            var requiredTime = level < SlowRateStartLevel ? fastRate : slowRate;

            if (remainingTime < requiredTime)
            {
                break;
            }

            remainingTime -= requiredTime;
            level++;
        }

        return level;
    }
}