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
///     At most <c>MaxNumber</c> numbers can ever be popped, so a flag per number up to <c>MaxNumber + 1</c> tracks removals;
///     the extra slot is never removed and stops the forward scan without a bounds check.
/// </remarks>
public sealed class SmallestInfiniteSetArray : ISmallestInfiniteSet
{
    private const int MaxNumber = 1000;

    private readonly bool[] _isRemoved = new bool[MaxNumber + 2];

    private int _smallestNumber = 1;

    /// <inheritdoc />
    /// <remarks>
    ///     Time complexity - O(n)
    ///     Space complexity - O(1)
    /// </remarks>
    public int PopSmallest()
    {
        var smallestNumber = _smallestNumber;

        _isRemoved[smallestNumber] = true;

        while (_isRemoved[_smallestNumber])
        {
            _smallestNumber++;
        }

        return smallestNumber;
    }

    /// <inheritdoc />
    /// <remarks>
    ///     Time complexity - O(1)
    ///     Space complexity - O(1)
    /// </remarks>
    public void AddBack(int num)
    {
        _isRemoved[num] = false;

        _smallestNumber = Math.Min(_smallestNumber, num);
    }
}