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

namespace LeetCode.Algorithms.RangeFrequencyQueries;

/// <inheritdoc />
/// <remarks>
///     Scans every element of the range and counts the ones equal to the value.
/// </remarks>
public sealed class RangeFrequencyQueriesBruteForce : IRangeFrequencyQueries
{
    private readonly int[] _values;

    /// <summary>
    ///     Initializes a new instance of the <see cref="RangeFrequencyQueriesBruteForce" /> class.
    /// </summary>
    /// <param name="arr">The array to answer frequency queries on.</param>
    /// <remarks>
    ///     Time complexity - O(1)
    ///     Space complexity - O(1)
    /// </remarks>
    public RangeFrequencyQueriesBruteForce(int[] arr)
    {
        _values = arr;
    }

    /// <inheritdoc />
    /// <remarks>
    ///     Time complexity - O(n)
    ///     Space complexity - O(1)
    /// </remarks>
    public int Query(int left, int right, int value)
    {
        var frequency = 0;

        for (var i = left; i <= right; i++)
        {
            var currentValue = _values[i];

            if (currentValue == value)
            {
                frequency++;
            }
        }

        return frequency;
    }
}