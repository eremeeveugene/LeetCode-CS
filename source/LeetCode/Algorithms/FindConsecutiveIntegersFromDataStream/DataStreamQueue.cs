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
///     Keeps the last k integers in a queue and tracks how many of them are equal to the target value.
/// </remarks>
public sealed class DataStreamQueue : IDataStream
{
    private readonly int _k;
    private readonly Queue<int> _lastNumsQueue = new();
    private readonly int _value;

    private int _valueCount;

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
    public DataStreamQueue(int value, int k)
    {
        _value = value;
        _k = k;
    }

    /// <inheritdoc />
    /// <remarks>
    ///     Time complexity - O(1) amortized
    ///     Space complexity - O(k)
    /// </remarks>
    public bool Consec(int num)
    {
        _lastNumsQueue.Enqueue(num);

        if (num == _value)
        {
            _valueCount++;
        }

        if (_lastNumsQueue.Count <= _k)
        {
            return _valueCount == _k;
        }

        var removedNum = _lastNumsQueue.Dequeue();

        if (removedNum == _value)
        {
            _valueCount--;
        }

        return _valueCount == _k;
    }
}