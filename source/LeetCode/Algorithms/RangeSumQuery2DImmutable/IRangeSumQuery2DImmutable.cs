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

/// <summary>
///     https://leetcode.com/problems/range-sum-query-2d-immutable/description/
/// </summary>
public interface IRangeSumQuery2DImmutable
{
    /// <summary>
    ///     Computes the sum of the elements inside the rectangle defined by its upper left corner
    ///     (<paramref name="row1" />, <paramref name="col1" />) and lower right corner (<paramref name="row2" />,
    ///     <paramref name="col2" />), inclusive, of the underlying immutable matrix.
    /// </summary>
    /// <param name="row1">The row of the upper left corner.</param>
    /// <param name="col1">The column of the upper left corner.</param>
    /// <param name="row2">The row of the lower right corner.</param>
    /// <param name="col2">The column of the lower right corner.</param>
    /// <returns>The sum of the elements within the given rectangle.</returns>
    int SumRegion(int row1, int col1, int row2, int col2);
}