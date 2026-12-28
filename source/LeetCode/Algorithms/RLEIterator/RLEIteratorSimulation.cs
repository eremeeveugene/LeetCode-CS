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

namespace LeetCode.Algorithms.RLEIterator;

/// <inheritdoc />
/// <remarks>
///     Walks the encoded array run by run, storing the number of elements left in the current run in place.
/// </remarks>
public sealed class RLEIteratorSimulation : IRLEIterator
{
    private readonly int[] _encoding;

    private int _runIndex;

    /// <summary>
    ///     Initializes a new iterator over the sequence described by <paramref name="encoding" />.
    /// </summary>
    /// <param name="encoding">The run-length encoded array of alternating counts and values.</param>
    /// <remarks>
    ///     Time complexity - O(1)
    ///     Space complexity - O(1)
    /// </remarks>
    public RLEIteratorSimulation(int[] encoding)
    {
        _encoding = encoding;
    }

    /// <inheritdoc />
    /// <remarks>
    ///     Time complexity - O(m), where m is the length of the encoded array
    ///     Space complexity - O(1)
    /// </remarks>
    public int Next(int n)
    {
        while (_runIndex < _encoding.Length)
        {
            var count = _encoding[_runIndex];

            if (count >= n)
            {
                _encoding[_runIndex] = count - n;

                return _encoding[_runIndex + 1];
            }

            n -= count;

            _runIndex += 2;
        }

        return -1;
    }
}