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
///     Stores the sorted indices of each value and counts the indices inside the range with two binary searches.
/// </remarks>
public sealed class RangeFrequencyQueriesBinarySearch : IRangeFrequencyQueries
{
    private readonly Dictionary<int, List<int>> _valueToIndicesDictionary = [];

    /// <summary>
    ///     Initializes a new instance of the <see cref="RangeFrequencyQueriesBinarySearch" /> class.
    /// </summary>
    /// <param name="arr">The array to answer frequency queries on.</param>
    /// <remarks>
    ///     Time complexity - O(n)
    ///     Space complexity - O(n)
    /// </remarks>
    public RangeFrequencyQueriesBinarySearch(int[] arr)
    {
        var n = arr.Length;

        for (var i = 0; i < n; i++)
        {
            var value = arr[i];

            if (!_valueToIndicesDictionary.TryGetValue(value, out var indices))
            {
                indices = [];

                _valueToIndicesDictionary[value] = indices;
            }

            indices.Add(i);
        }
    }

    /// <inheritdoc />
    /// <remarks>
    ///     Time complexity - O(log n)
    ///     Space complexity - O(1)
    /// </remarks>
    public int Query(int left, int right, int value)
    {
        if (!_valueToIndicesDictionary.TryGetValue(value, out var indices))
        {
            return 0;
        }

        var startPosition = GetLowerBound(indices, left);
        var endPosition = GetLowerBound(indices, right + 1);

        return endPosition - startPosition;
    }

    /// <summary>
    ///     Finds the position of the first index in <paramref name="indices" /> that is greater than or equal to
    ///     <paramref name="target" />.
    /// </summary>
    /// <param name="indices">The indices sorted in ascending order.</param>
    /// <param name="target">The index to search for.</param>
    /// <returns>The position of the first index not less than <paramref name="target" />, or the count when none exists.</returns>
    /// <remarks>
    ///     Time complexity - O(log n)
    ///     Space complexity - O(1)
    /// </remarks>
    private static int GetLowerBound(List<int> indices, int target)
    {
        var low = 0;
        var high = indices.Count;

        while (low < high)
        {
            var middle = low + ((high - low) / 2);

            if (indices[middle] < target)
            {
                low = middle + 1;
            }
            else
            {
                high = middle;
            }
        }

        return low;
    }
}