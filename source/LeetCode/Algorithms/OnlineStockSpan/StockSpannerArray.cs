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

namespace LeetCode.Algorithms.OnlineStockSpan;

/// <inheritdoc />
/// <remarks>
///     Keeps a monotonically decreasing stack of prices with the span each one has already absorbed, backed by fixed-size
///     arrays sized for the maximum number of calls.
/// </remarks>
public sealed class StockSpannerArray : IStockSpanner
{
    private const int MaxCallsCount = 10_000;

    private readonly int[] _prices = new int[MaxCallsCount];
    private readonly int[] _spans = new int[MaxCallsCount];

    private int _count;

    /// <inheritdoc />
    /// <remarks>
    ///     Time complexity - O(1) amortized
    ///     Space complexity - O(1)
    /// </remarks>
    public int Next(int price)
    {
        var span = 1;

        while (_count > 0 && _prices[_count - 1] <= price)
        {
            _count--;

            span += _spans[_count];
        }

        _prices[_count] = price;
        _spans[_count] = span;

        _count++;

        return span;
    }
}