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

namespace LeetCode.Algorithms.FindConsecutiveIntegersFromDataStream;

/// <inheritdoc />
/// <remarks>
///     Counts how many integers in a row at the end of the stream are equal to the target value.
/// </remarks>
public sealed class DataStreamCounting : IDataStream
{
    private readonly int _k;
    private readonly int _value;

    private int _consecutiveCount;

    /// <summary>
    ///     Initializes an empty stream that looks for <paramref name="k" /> consecutive occurrences of
    ///     <paramref name="value" />.
    /// </summary>
    /// <param name="value">The target value.</param>
    /// <param name="k">The number of last integers that must be equal to the target value.</param>
    /// <remarks>
    ///     Time complexity - O(1)
    ///     Space complexity - O(1)
    /// </remarks>
    public DataStreamCounting(int value, int k)
    {
        _value = value;
        _k = k;
    }

    /// <inheritdoc />
    /// <remarks>
    ///     Time complexity - O(1)
    ///     Space complexity - O(1)
    /// </remarks>
    public bool Consec(int num)
    {
        if (num == _value)
        {
            _consecutiveCount++;
        }
        else
        {
            _consecutiveCount = 0;
        }

        return _consecutiveCount >= _k;
    }
}