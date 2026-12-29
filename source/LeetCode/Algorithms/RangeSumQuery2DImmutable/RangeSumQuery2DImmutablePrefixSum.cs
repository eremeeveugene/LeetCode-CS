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

namespace LeetCode.Algorithms.RangeSumQuery2DImmutable;

/// <inheritdoc />
public sealed class RangeSumQuery2DImmutablePrefixSum : IRangeSumQuery2DImmutable
{
    private readonly int[,] _prefixSum;

    /// <summary>
    ///     Initializes a new instance of the <see cref="RangeSumQuery2DImmutablePrefixSum" /> class.
    /// </summary>
    /// <param name="matrix">The matrix of integers to query region sums on.</param>
    /// <remarks>
    ///     Time complexity - O(m * n), where m is the number of rows and n is the number of columns
    ///     Space complexity - O(m * n), where m is the number of rows and n is the number of columns
    /// </remarks>
    public RangeSumQuery2DImmutablePrefixSum(int[][] matrix)
    {
        var m = matrix.Length;
        var n = matrix[0].Length;

        _prefixSum = new int[m + 1, n + 1];

        for (var i = 0; i < m; i++)
        {
            var row = matrix[i];
            var rowSum = 0;

            for (var j = 0; j < n; j++)
            {
                rowSum += row[j];

                _prefixSum[i + 1, j + 1] = _prefixSum[i, j + 1] + rowSum;
            }
        }
    }

    /// <inheritdoc />
    /// <remarks>
    ///     Time complexity - O(1)
    ///     Space complexity - O(1)
    /// </remarks>
    public int SumRegion(int row1, int col1, int row2, int col2)
    {
        var total = _prefixSum[row2 + 1, col2 + 1];
        var above = _prefixSum[row1, col2 + 1];
        var left = _prefixSum[row2 + 1, col1];
        var aboveLeft = _prefixSum[row1, col1];

        return total - above - left + aboveLeft;
    }
}